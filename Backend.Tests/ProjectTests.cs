using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public class ProjectTests
{
    [Fact]
    public async Task GetAll_WithoutLogin_ReturnsOk()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/projects");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutLogin_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var project = new CreateProjectDto
        {
            Titel = "Test Project",
            Beschrijving = "Test Beschrijving",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/project"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/projects",
            project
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

        var email = $"gast-{Guid.NewGuid()}@test.com";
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

        var project = new CreateProjectDto
        {
            Titel = "Gast Project",
            Beschrijving = "Gast should not be allowed",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/gast-project"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/projects",
            project
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode
        );
    }

    [Fact]
    public async Task Create_AsEditor_ReturnsCreatedAndSavesProject()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"editor-{Guid.NewGuid()}@test.com";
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

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var project = new CreateProjectDto
        {
            Titel = "Editor Project",
            Beschrijving = "Created by Editor",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/editor-project"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/projects",
            project
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );

        using var checkScope = factory.Services.CreateScope();

        var checkDb = checkScope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        var savedProject = checkDb.Projects
            .FirstOrDefault(p => p.Titel == "Editor Project");

        Assert.NotNull(savedProject);
        Assert.Equal("Created by Editor", savedProject!.Beschrijving);
        Assert.Equal("Test", savedProject.Categorie);
    }

    [Fact]
    public async Task Create_AsAdmin_ReturnsCreated()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"admin-{Guid.NewGuid()}@test.com";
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

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var project = new CreateProjectDto
        {
            Titel = "Admin Project",
            Beschrijving = "Created by Admin",
            Categorie = "Test",
            GitHubUrl = "https://github.com/test/admin-project"
        };

        // Act
        var response = await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/projects",
            project
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );
    }

    [Fact]
    public async Task GetById_ExistingProject_ReturnsCorrectData()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();

        int projectId;

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var project = new Project
            {
                Titel = "Test Project",
                Beschrijving = "Project for GET test",
                Categorie = "Test",
                GitHubUrl = "https://github.com/test/get-project"
            };

            db.Projects.Add(project);
            await db.SaveChangesAsync();

            projectId = project.Id;
        }

        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            $"/api/projects/{projectId}"
        );

        var responseText =
            await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        Assert.Contains(
            "Test Project",
            responseText
        );

        Assert.Contains(
            "Project for GET test",
            responseText
        );

        Assert.Contains(
            "https://github.com/test/get-project",
            responseText
        );
    }

    [Fact]
    public async Task Update_AsEditor_ReturnsOkAndUpdatesProject()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"editor-update-{Guid.NewGuid()}@test.com";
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

        int projectId;

        using (var scope = factory.Services.CreateScope())
        {
            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            await userManager.AddToRoleAsync(user!, "Editor");

            var db = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var project = new Project
            {
                Titel = "Old Title",
                Beschrijving = "Old Description",
                Categorie = "Test",
                GitHubUrl = "https://github.com/test/old"
            };

            db.Projects.Add(project);
            await db.SaveChangesAsync();

            projectId = project.Id;
        }

        await CsrfTestHelper.PostAsJsonWithCsrfAsync(
            client,
            "/api/Auth/login",
            new LoginDto
            {
                Email = email,
                Password = password
            }
        );

        var updateDto = new UpdateProjectDto
        {
            Titel = "Updated Title",
            Beschrijving = "Updated Description",
            Categorie = "Updated",
            GitHubUrl = "https://github.com/test/updated"
        };

        // Act
        var response = await CsrfTestHelper.PutAsJsonWithCsrfAsync(
            client,
            $"/api/projects/{projectId}",
            updateDto
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        using var checkScope = factory.Services.CreateScope();

        var checkDb = checkScope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        var updatedProject =
            await checkDb.Projects.FindAsync(projectId);

        Assert.NotNull(updatedProject);

        Assert.Equal(
            "Updated Title",
            updatedProject!.Titel
        );

        Assert.Equal(
            "Updated Description",
            updatedProject.Beschrijving
        );

        Assert.Equal(
            "Updated",
            updatedProject.Categorie
        );
    }

    [Fact]
    public async Task Delete_AsAdmin_ReturnsNoContentAndDeletesProject()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var email = $"admin-delete-{Guid.NewGuid()}@test.com";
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

        int projectId;

        using (var scope = factory.Services.CreateScope())
        {
            var userManager =
                scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            await userManager.AddToRoleAsync(user!, "Admin");

            var db = scope.ServiceProvider
                .GetRequiredService<PortfolioDbContext>();

            var project = new Project
            {
                Titel = "Delete Project",
                Beschrijving = "Project to delete",
                Categorie = "Test",
                GitHubUrl = "https://github.com/test/delete"
            };

            db.Projects.Add(project);
            await db.SaveChangesAsync();

            projectId = project.Id;
        }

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
            $"/api/projects/{projectId}"
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode
        );

        using var checkScope = factory.Services.CreateScope();

        var checkDb = checkScope.ServiceProvider
            .GetRequiredService<PortfolioDbContext>();

        var deletedProject =
            await checkDb.Projects.FindAsync(projectId);

        Assert.Null(deletedProject);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        // Arrange
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync(
            "/api/projects/999999"
        );

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }
}