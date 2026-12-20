using ApiTests.Models;
using ApiTests.Support;
using FluentAssertions;
using RestSharp;
using TechTalk.SpecFlow;

namespace ApiTests.StepDefinitions;

[Binding]
public class RestfulBookerSteps
{
    private const string BaseUrl = "https://restful-booker.herokuapp.com";

    private readonly ScenarioContext _context;
    private RestClient _client;

    public RestfulBookerSteps(ScenarioContext context) => _context = context;

    private int BookingId => _context.Get<int>("bookingId");
    private string Token => _context.Get<string>("token");
    private RestResponse Response => _context.Get<RestResponse>("response");

    private static Booking BuildBooking(string first, string last, int price) => new()
    {
        FirstName = first,
        LastName = last,
        TotalPrice = price,
        DepositPaid = true,
        BookingDates = new BookingDates { CheckIn = "2026-01-01", CheckOut = "2026-01-10" },
        AdditionalNeeds = "Breakfast"
    };

    private async Task<RestResponse> Execute(RestRequest request)
    {
        var response = await _client.ExecuteAsync(request);
        _context["response"] = response;
        return response;
    }

    // ---------- Background ----------

    [Given(@"the Restful-Booker API is available")]
    public async Task GivenTheApiIsAvailable()
    {
        _client = new RestClient(BaseUrl);
        var response = await _client.ExecuteAsync(new RestRequest("ping"));
        ((int)response.StatusCode).Should().Be(201, "the /ping health check returns 201 Created");
    }

    [Given(@"I am authorized as admin")]
    public async Task GivenIAmAuthorizedAsAdmin()
    {
        var request = new RestRequest("auth", Method.Post)
            .AddJsonBody(new { username = "admin", password = "password123" });
        var response = await _client.ExecuteAsync(request);

        response.IsSuccessful.Should().BeTrue();
        var doc = System.Text.Json.JsonDocument.Parse(response.Content);
        var token = doc.RootElement.GetProperty("token").GetString();
        token.Should().NotBeNullOrEmpty();
        _context["token"] = token;
    }

    // ---------- Create ----------

    [Given(@"a booking exists for ""(.*)"" ""(.*)"" with total price (\d+)")]
    public async Task GivenABookingExists(string first, string last, int price)
    {
        var request = new RestRequest("booking", Method.Post)
            .AddHeader("Accept", "application/json")
            .AddJsonBody(BuildBooking(first, last, price));
        var response = await _client.ExecuteAsync(request);

        response.IsSuccessful.Should().BeTrue(response.Content);
        _context["bookingId"] = Json.Parse<CreateBookingResponse>(response.Content).BookingId;
    }

    [When(@"I create a booking for ""(.*)"" ""(.*)"" with total price (\d+)")]
    public async Task WhenICreateABooking(string first, string last, int price)
    {
        var request = new RestRequest("booking", Method.Post)
            .AddHeader("Accept", "application/json")
            .AddJsonBody(BuildBooking(first, last, price));
        var response = await Execute(request);

        if (response.IsSuccessful)
            _context["bookingId"] = Json.Parse<CreateBookingResponse>(response.Content).BookingId;
    }

    [Then(@"the response should contain a booking id")]
    public void ThenTheResponseShouldContainABookingId()
    {
        Json.Parse<CreateBookingResponse>(Response.Content).BookingId.Should().BeGreaterThan(0);
    }

    [Then(@"the created booking should have first name ""(.*)"" and last name ""(.*)""")]
    public void ThenTheCreatedBookingShouldHaveNames(string first, string last)
    {
        var booking = Json.Parse<CreateBookingResponse>(Response.Content).Booking;
        booking.FirstName.Should().Be(first);
        booking.LastName.Should().Be(last);
    }

    // ---------- Read ----------

    [When(@"I request the booking by its id")]
    public async Task WhenIRequestTheBookingById()
    {
        var request = new RestRequest($"booking/{BookingId}")
            .AddHeader("Accept", "application/json");
        await Execute(request);
    }

    [When(@"I request the list of all bookings")]
    public async Task WhenIRequestAllBookings()
    {
        var request = new RestRequest("booking").AddHeader("Accept", "application/json");
        await Execute(request);
    }

    [Then(@"the list should not be empty")]
    public void ThenTheListShouldNotBeEmpty()
    {
        var doc = System.Text.Json.JsonDocument.Parse(Response.Content);
        doc.RootElement.GetArrayLength().Should().BeGreaterThan(0);
    }

    [Then(@"the returned booking should have first name ""(.*)"" and last name ""(.*)""")]
    public void ThenTheReturnedBookingShouldHaveNames(string first, string last)
    {
        var booking = Json.Parse<Booking>(Response.Content);
        booking.FirstName.Should().Be(first);
        booking.LastName.Should().Be(last);
    }

    [Then(@"the returned booking should have total price (\d+)")]
    public void ThenTheReturnedBookingShouldHaveTotalPrice(int price)
    {
        Json.Parse<Booking>(Response.Content).TotalPrice.Should().Be(price);
    }

    // ---------- Update ----------

    [When(@"I update the booking to ""(.*)"" ""(.*)"" with total price (\d+)")]
    public async Task WhenIUpdateTheBooking(string first, string last, int price)
    {
        var request = new RestRequest($"booking/{BookingId}", Method.Put)
            .AddHeader("Accept", "application/json")
            .AddHeader("Cookie", $"token={Token}")
            .AddJsonBody(BuildBooking(first, last, price));
        await Execute(request);
    }

    [When(@"I partially update the booking first name to ""(.*)""")]
    public async Task WhenIPartiallyUpdateTheBooking(string first)
    {
        var request = new RestRequest($"booking/{BookingId}", Method.Patch)
            .AddHeader("Accept", "application/json")
            .AddHeader("Cookie", $"token={Token}")
            .AddJsonBody(new { firstname = first });
        await Execute(request);
    }

    [When(@"I update the booking without a token")]
    public async Task WhenIUpdateTheBookingWithoutToken()
    {
        var request = new RestRequest($"booking/{BookingId}", Method.Put)
            .AddHeader("Accept", "application/json")
            .AddJsonBody(BuildBooking("Hacker", "Anonymous", 1));
        await Execute(request);
    }

    // ---------- Delete ----------

    [When(@"I delete the booking")]
    public async Task WhenIDeleteTheBooking()
    {
        var request = new RestRequest($"booking/{BookingId}", Method.Delete)
            .AddHeader("Cookie", $"token={Token}");
        await Execute(request);
    }

    [Then(@"requesting the booking again should return status code (\d+)")]
    public async Task ThenRequestingTheBookingAgainShouldReturn(int expected)
    {
        var response = await _client.ExecuteAsync(new RestRequest($"booking/{BookingId}"));
        ((int)response.StatusCode).Should().Be(expected);
    }
}
