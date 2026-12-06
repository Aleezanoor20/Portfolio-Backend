using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public class BlogpostTests
{
    [Fact]
    public async Task GetAll_WithoutLogin_ReturnsOk()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/blogposts");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ExistingBlogpost_ReturnsOk()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();

        int blogpostId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var blogpost = new Blogpost
            {
                Titel = "Test Blogpost",
                Inhoud = "Content for GET test"
            };

            db.Blogposts.Add(blogpost);
            await db.SaveChangesAsync();

            blogpostId = blogpost.Id;
        }

        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            $"/api/blogposts/{blogpostId}"
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutLogin_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var blogpost = new CreateBlogpostDto
        {
            Titel = "Test Blogpost",
            Inhoud = "Test Content"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/blogposts",
            blogpost
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Create_AsGast_ReturnsForbidden()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"gast-blog-{Guid.NewGuid()}@test.com";
        var password = "Test123!";

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            new RegisterDto
            {
                Email = email,
                Password = password
            }
        );

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var blogpost = new CreateBlogpostDto
        {
            Titel = "Gast Blogpost",
            Inhoud = "Gast should not be allowed"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/blogposts",
            blogpost
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Create_AsEditor_ReturnsCreated()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"editor-blog-{Guid.NewGuid()}@test.com";
        var password = "Test123!";

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            new RegisterDto
            {
                Email = email,
                Password = password
            }
        );

        using (var scope = factory.Services.CreateScope())
        {
            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            await userManager.AddToRoleAsync(user!, "Editor");
        }

        // Login after role change
        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var blogpost = new CreateBlogpostDto
        {
            Titel = "Editor Blogpost",
            Inhoud = "Created by Editor"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/blogposts",
            blogpost
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Create_AsAdmin_ReturnsCreated()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"admin-blog-{Guid.NewGuid()}@test.com";
        var password = "Test123!";

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            new RegisterDto
            {
                Email = email,
                Password = password
            }
        );

        using (var scope = factory.Services.CreateScope())
        {
            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            await userManager.AddToRoleAsync(user!, "Admin");
        }

        // Login after role change
        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var blogpost = new CreateBlogpostDto
        {
            Titel = "Admin Blogpost",
            Inhoud = "Created by Admin"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/blogposts",
            blogpost
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Update_AsEditor_ReturnsOk()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"editor-update-blog-{Guid.NewGuid()}@test.com";
        var password = "Test123!";

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            new RegisterDto
            {
                Email = email,
                Password = password
            }
        );

        int blogpostId;

        using (var scope = factory.Services.CreateScope())
        {
            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            await userManager.AddToRoleAsync(user!, "Editor");

            var db = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var blogpost = new Blogpost
            {
                Titel = "Old Blogpost",
                Inhoud = "Old Content"
            };

            db.Blogposts.Add(blogpost);
            await db.SaveChangesAsync();

            blogpostId = blogpost.Id;
        }

        // Login after role change
        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var updateDto = new UpdateBlogpostDto
        {
            Titel = "Updated Blogpost",
            Inhoud = "Updated Content"
        };

        // Act
        var response = await CsrfTestHelper.PutAsJsonWithCsrfAsync(
            client,
            $"/api/blogposts/{blogpostId}",
            updateDto
        );

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AsAdmin_ReturnsNoContent()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"admin-delete-blog-{Guid.NewGuid()}@test.com";
        var password = "Test123!";

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/register",
            new RegisterDto
            {
                Email = email,
                Password = password
            }
        );

        int blogpostId;

        using (var scope = factory.Services.CreateScope())
        {
            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            await userManager.AddToRoleAsync(user!, "Admin");

            var db = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var blogpost = new Blogpost
            {
                Titel = "Delete Blogpost",
                Inhoud = "Blogpost to delete"
            };

            db.Blogposts.Add(blogpost);
            await db.SaveChangesAsync();

            blogpostId = blogpost.Id;
        }

        // Login after role change
        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        // Act
        var response = await CsrfTestHelper.DeleteWithCsrfAsync(
            client,
            $"/api/blogposts/{blogpostId}"
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode
        );
    }
}