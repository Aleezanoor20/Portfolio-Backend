using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Database
if (builder.Environment.EnvironmentName == "Testing")
{
    var testDatabaseName = $"TestDatabase-{Guid.NewGuid()}";

    builder.Services.AddDbContext<PortfolioDbContext>(options =>
        options.UseInMemoryDatabase(testDatabaseName));
}
else
{
    builder.Services.AddDbContext<PortfolioDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));
}

// Identity
builder.Services.AddIdentityApiEndpoints<User>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>();

// Authorization
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanEditContent", policy =>
        policy.RequireRole("Editor", "Admin"));

builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<BlogpostService>();

var app = builder.Build();
var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                       ForwardedHeaders.XForwardedProto
};

forwardedHeadersOptions.KnownNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();

app.UseForwardedHeaders(forwardedHeadersOptions);

// Create roles and promote test accounts
using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    await RoleSeeder.SeedRolesAsync(roleManager);

    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<User>>();

var user = await userManager.FindByEmailAsync("azuretest@gmail.com");
    if (user != null && !await userManager.IsInRoleAsync(user, "Editor"))
    {
        await userManager.AddToRoleAsync(user, "Editor");
    }

    var adminUser = await userManager.FindByEmailAsync("admintest@gmail.com");

    if (adminUser != null && !await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}


// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }