using Examen.API.Controllers;
using Examen.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Examen.Tests.API;

public class AuthControllerTests
{
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ExamenSecretKey2026!CleanArchitecture@NetTenProject",
                ["Jwt:Issuer"] = "Examen.API",
                ["Jwt:Audience"] = "Examen.FrontEndMVC",
                ["Jwt:ExpireMinutes"] = "60",
                ["ApiCredentials:Username"] = "admin",
                ["ApiCredentials:Password"] = "Examen2026!"
            })
            .Build();

        _controller = new AuthController(config);
    }

    [Fact]
    public void Login_CredencialesValidas_RetornaToken()
    {
        var request = new LoginRequest { Username = "admin", Password = "Examen2026!" };

        var result = _controller.Login(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<LoginResponse>(okResult.Value);
        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.True(response.Expiration > DateTime.UtcNow);
    }

    [Fact]
    public void Login_UsuarioIncorrecto_RetornaUnauthorized()
    {
        var request = new LoginRequest { Username = "hacker", Password = "Examen2026!" };

        var result = _controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public void Login_PasswordIncorrecta_RetornaUnauthorized()
    {
        var request = new LoginRequest { Username = "admin", Password = "wrongpass" };

        var result = _controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public void Login_CredencialesVacias_RetornaUnauthorized()
    {
        var request = new LoginRequest { Username = "", Password = "" };

        var result = _controller.Login(request);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public void Login_TokenTieneExpiracionFutura()
    {
        var request = new LoginRequest { Username = "admin", Password = "Examen2026!" };

        var result = _controller.Login(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<LoginResponse>(okResult.Value);
        var diff = response.Expiration - DateTime.UtcNow;
        Assert.True(diff.TotalMinutes > 55 && diff.TotalMinutes <= 60);
    }
}
