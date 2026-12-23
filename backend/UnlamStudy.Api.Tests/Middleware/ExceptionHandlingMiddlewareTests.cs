using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using UnlamStudy.Api.Middleware;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Api.Tests.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenForbiddenExceptionThrown_ShouldReturn403ProblemDetails()
    {
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new ForbiddenException("Solo podés ver el progreso compartido de amigos aceptados."),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/friends/test/progress";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(
            context.Response.Body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        problem.Should().NotBeNull();
        problem!.Status.Should().Be(StatusCodes.Status403Forbidden);
        problem.Detail.Should().Contain("amigos aceptados");
    }

    [Fact]
    public async Task InvokeAsync_WhenConflictExceptionThrown_ShouldReturn409ProblemDetails()
    {
        var middleware = new ExceptionHandlingMiddleware(
            _ => throw new ConflictException("Ya sos amigo de este estudiante."),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/friends/requests";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
    }
}
