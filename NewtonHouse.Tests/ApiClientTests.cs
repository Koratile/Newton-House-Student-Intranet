using System.Net;
using System.Text;
using FluentAssertions;
using NewtonHouse.Core.Clients;

namespace NewtonHouse.Tests.Clients;

public class ApiClientTests
{
    private sealed class StubHandler : HttpMessageHandler
    {
        public Func<HttpRequestMessage, HttpResponseMessage> Responder { get; set; }
            = _ => new HttpResponseMessage(HttpStatusCode.OK);

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(Responder(request));
    }

    private static (ApiClient client, StubHandler handler) Build()
    {
        var handler = new StubHandler();
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://test/") };
        return (new ApiClient(http), handler);
    }

    // ── GET ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAsync_ReturnsData_WhenEnvelopeHasData()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"Success\":true,\"Data\":42,\"Message\":\"ok\",\"Errors\":[]}",
                Encoding.UTF8, "application/json")
        };

        var result = await client.GetAsync<int>("/x");

        result.Should().Be(42);
    }

    [Fact]
    public async Task GetAsync_ReturnsDefault_WhenEnvelopeIsNull()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        };

        var result = await client.GetAsync<int?>("/x");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAsync_ThrowsHttpRequestException_On401()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.Unauthorized);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync<int>("/x"));
    }

    [Fact]
    public async Task GetAsync_ThrowsHttpRequestException_On500()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync<int>("/x"));
    }

    [Fact]
    public async Task GetAsync_ThrowsHttpRequestException_On404()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.NotFound);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync<int>("/x"));
    }

    [Fact]
    public async Task GetAsync_CallsCorrectUrl()
    {
        var (client, handler) = Build();
        Uri? captured = null;
        handler.Responder = req =>
        {
            captured = req.RequestUri;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"Success\":true,\"Data\":1}",
                    Encoding.UTF8, "application/json")
            };
        };

        await client.GetAsync<int>("/api/notices");

        captured.Should().NotBeNull();
        captured!.AbsolutePath.Should().Be("/api/notices");
    }

    // ── POST ───────────────────────────────────────────────────────

    [Fact]
    public async Task PostAsync_SendsJsonAndDeserializesResponse()
    {
        var (client, handler) = Build();
        HttpRequestMessage? captured = null;
        handler.Responder = req =>
        {
            captured = req;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "{\"Success\":true,\"Data\":{\"Id\":7}}",
                    Encoding.UTF8, "application/json")
            };
        };

        var result = await client.PostAsync<object, Dto>("/x", new { A = 1 });

        result.Should().NotBeNull();
        result!.Id.Should().Be(7);
        captured!.Method.Should().Be(HttpMethod.Post);
    }

    [Fact]
    public async Task PostAsync_ThrowsHttpRequestException_On400()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.BadRequest);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.PostAsync<object, Dto>("/x", new { A = 1 }));
    }

    // ── PUT ────────────────────────────────────────────────────────

    [Fact]
    public async Task PutAsync_CompletesWithoutError_OnSuccess()
    {
        var (client, handler) = Build();
        HttpRequestMessage? captured = null;
        handler.Responder = req =>
        {
            captured = req;
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        };

        await client.PutAsync("/x", new { A = 1 });

        captured!.Method.Should().Be(HttpMethod.Put);
    }

    [Fact]
    public async Task PutAsync_ThrowsHttpRequestException_On500()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.PutAsync("/x", new { A = 1 }));
    }

    // ── DELETE ─────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_CompletesWithoutError_OnSuccess()
    {
        var (client, handler) = Build();
        HttpRequestMessage? captured = null;
        handler.Responder = req =>
        {
            captured = req;
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        };

        await client.DeleteAsync("/x");

        captured!.Method.Should().Be(HttpMethod.Delete);
    }

    [Fact]
    public async Task DeleteAsync_ThrowsHttpRequestException_On404()
    {
        var (client, handler) = Build();
        handler.Responder = _ => new HttpResponseMessage(HttpStatusCode.NotFound);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.DeleteAsync("/x"));
    }

    // ── helper DTO ────────────────────────────────────────────────

    private sealed class Dto
    {
        public int Id { get; set; }
    }
}