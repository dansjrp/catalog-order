using CatalogOrder.Application.Common.Models;
using FluentAssertions;

namespace CatalogOrder.Tests;

public class ApiResponseTests
{
    [Fact]
    public void Success_ShouldCreateSuccessResponse()
    {
        // Arrange
        var data = "test data";

        // Act
        var response = ApiResponse<string>.Success(data);

        // Assert
        response.Should().NotBeNull();
        response.CodRetorno.Should().Be(0);
        response.Data.Should().Be(data);
        response.Mensagem.Should().BeNull();
    }

    [Fact]
    public void Error_ShouldCreateErrorResponse()
    {
        // Arrange
        var errorMessage = "Something went wrong";

        // Act
        var response = ApiResponse<string>.Error(errorMessage);

        // Assert
        response.Should().NotBeNull();
        response.CodRetorno.Should().Be(1);
        response.Data.Should().BeNull();
        response.Mensagem.Should().Be(errorMessage);
    }

    [Fact]
    public void Error_ShouldCreateErrorResponseWithDefaultMessage_WhenMessageIsNull()
    {
        // Act
        var response = ApiResponse<string>.Error(null!);

        // Assert
        response.Should().NotBeNull();
        response.CodRetorno.Should().Be(1);
        response.Data.Should().BeNull();
        response.Mensagem.Should().Be("An error occurred");
    }
}
