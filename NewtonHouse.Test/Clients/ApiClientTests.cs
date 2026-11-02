using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Protected;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Common;
using System;
using System.Net;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace NewtonHouse.Test.Clients;

public class ApiClientTests
{
    [Fact]
    public async Task GetAsync_ShouldReturnData_WhenApiReturnsSuccess()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = JsonContent.Create(new ApiResponse<string> { Success = true, Data = "Hello World" })
        };

        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("https://localhost/") };
        var apiClient = new ApiClient(httpClient);

        // Act
        var result = await apiClient.GetAsync<string>("api/test");

        // Assert
        Assert.Equal("Hello World", result);
    }

    [Fact]
    public async Task GetAsync_ShouldThrowException_WhenApiFails()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.BadRequest,
            Content = JsonContent.Create(new ApiResponse<string> { Success = false, Message = "Bad Request Error" })
        };

        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("https://localhost/") };
        var apiClient = new ApiClient(httpClient);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => apiClient.GetAsync<string>("api/test"));
        Assert.Contains("Bad Request Error", exception.Message);
    }
}