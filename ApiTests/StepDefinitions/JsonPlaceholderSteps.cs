using ApiTests.Models;
using ApiTests.Support;
using FluentAssertions;
using RestSharp;
using TechTalk.SpecFlow;

namespace ApiTests.StepDefinitions;

[Binding]
public class JsonPlaceholderSteps
{
    private const string BaseUrl = "https://jsonplaceholder.typicode.com";

    private readonly ScenarioContext _context;
    private RestClient _client;

    public JsonPlaceholderSteps(ScenarioContext context) => _context = context;

    private RestResponse Response => _context.Get<RestResponse>("response");

    private async Task Execute(RestRequest request)
    {
        _context["response"] = await _client.ExecuteAsync(request);
    }

    [Given(@"the JSONPlaceholder API is available")]
    public void GivenTheApiIsAvailable() => _client = new RestClient(BaseUrl);

    // ---------- GET ----------

    [When(@"I request all posts")]
    public async Task WhenIRequestAllPosts() => await Execute(new RestRequest("posts"));

    [When(@"I request the post with id (\d+)")]
    public async Task WhenIRequestPostById(int id) => await Execute(new RestRequest($"posts/{id}"));

    [When(@"I request posts of user (\d+)")]
    public async Task WhenIRequestPostsOfUser(int userId)
    {
        var request = new RestRequest("posts").AddQueryParameter("userId", userId.ToString());
        await Execute(request);
    }

    [Then(@"the response should contain (\d+) posts")]
    public void ThenResponseShouldContainPosts(int count)
    {
        Json.Parse<List<Post>>(Response.Content).Should().HaveCount(count);
    }

    [Then(@"the post should have id (\d+) and user id (\d+)")]
    public void ThenPostShouldHaveIds(int id, int userId)
    {
        var post = Json.Parse<Post>(Response.Content);
        post.Id.Should().Be(id);
        post.UserId.Should().Be(userId);
    }

    [Then(@"the post should have id (\d+)")]
    public void ThenPostShouldHaveId(int id)
    {
        Json.Parse<Post>(Response.Content).Id.Should().Be(id);
    }

    [Then(@"the post title should not be empty")]
    public void ThenPostTitleShouldNotBeEmpty()
    {
        Json.Parse<Post>(Response.Content).Title.Should().NotBeNullOrWhiteSpace();
    }

    [Then(@"the post title should be ""(.*)""")]
    public void ThenPostTitleShouldBe(string title)
    {
        Json.Parse<Post>(Response.Content).Title.Should().Be(title);
    }

    [Then(@"all returned posts should belong to user (\d+)")]
    public void ThenAllPostsBelongToUser(int userId)
    {
        var posts = Json.Parse<List<Post>>(Response.Content);
        posts.Should().NotBeEmpty();
        posts.Should().OnlyContain(p => p.UserId == userId);
    }

    // ---------- POST / PUT / PATCH / DELETE ----------

    [When(@"I create a post with title ""(.*)"" body ""(.*)"" for user (\d+)")]
    public async Task WhenICreatePost(string title, string body, int userId)
    {
        var request = new RestRequest("posts", Method.Post)
            .AddJsonBody(new { title, body, userId });
        await Execute(request);
    }

    [When(@"I update post (\d+) with title ""(.*)"" body ""(.*)"" for user (\d+)")]
    public async Task WhenIUpdatePost(int id, string title, string body, int userId)
    {
        var request = new RestRequest($"posts/{id}", Method.Put)
            .AddJsonBody(new { id, title, body, userId });
        await Execute(request);
    }

    [When(@"I patch post (\d+) with title ""(.*)""")]
    public async Task WhenIPatchPost(int id, string title)
    {
        var request = new RestRequest($"posts/{id}", Method.Patch)
            .AddJsonBody(new { title });
        await Execute(request);
    }

    [When(@"I delete the post with id (\d+)")]
    public async Task WhenIDeletePost(int id) => await Execute(new RestRequest($"posts/{id}", Method.Delete));
}
