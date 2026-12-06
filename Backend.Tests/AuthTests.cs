using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public class AuthTests
{
    [Fact]
    public async Task Register_NewUser_ReturnsOkAndGetsGastRole()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"gast-{Guid.NewGuid()}@test.com";

        var registerDto = new RegisterDto
        {
            Email = email,
            Password = "Test123!"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            registerDto
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = factory.Services.CreateScope();

        var userManager =
            scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);
        Assert.True(await userManager.IsInRoleAsync(user!, "Gast"));
        Assert.False(await userManager.IsInRoleAsync(user!, "Editor"));
        Assert.False(await userManager.IsInRoleAsync(user!, "Admin"));
    }

    [Fact]
    public async Task Login_ValidUser_ReturnsOk()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"login-{Guid.NewGuid()}@test.com";
        var password = "Test123!";

        var registerDto = new RegisterDto
        {
            Email = email,
            Password = password
        };

        var registerResponse = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            registerDto
        );

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginDto = new LoginDto
        {
            Email = email,
            Password = password
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            loginDto
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"invalid-login-{Guid.NewGuid()}@test.com";
        var correctPassword = "Test123!";

        var registerResponse = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            new RegisterDto
            {
                Email = email,
                Password = correctPassword
            }
        );

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginDto = new LoginDto
        {
            Email = email,
            Password = "WrongPassword123!"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            loginDto
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }
}