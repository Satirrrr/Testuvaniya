using System.Net;
using FluentAssertions;
using RestSharp;
using TechTalk.SpecFlow;

namespace ApiTests.StepDefinitions;

/// <summary>Steps shared by both features.</summary>
[Binding]
public class CommonSteps
{
    private readonly ScenarioContext _context;

    public CommonSteps(ScenarioContext context) => _context = context;

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheResponseStatusCodeShouldBe(int expected)
    {
        var response = _context.Get<RestResponse>("response");
        ((int)response.StatusCode).Should().Be(expected,
            $"response content was: {response.Content}");
    }
}
