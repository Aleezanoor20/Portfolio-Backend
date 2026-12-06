using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class PortfolioDbContext : IdentityDbContext<User>
{
    public PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
        : base(options) { }

    public DbSet<Project> Projects { get; set; }
    public DbSet<Blogpost> Blogposts { get; set; }
    
    protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);

    builder.Entity<Project>().HasData(
        new Project
        {
            Id = 1,
            Titel = "Portfolio Website",
            Beschrijving = "A portfolio website created during my HBO-ICT studies.",
            Categorie = "Web Development",
            GitHubUrl = "https://github.com/",
            Datum = new DateTime(2026, 11, 20)
        },
        new Project
        {
            Id = 2,
            Titel = "Campus EventDesk",
            Beschrijving = "A project for managing activities, locations and event sessions.",
            Categorie = "Software Development",
            GitHubUrl = "https://github.com/",
            Datum = new DateTime(2026, 11, 10)
        }
    );

    builder.Entity<Blogpost>().HasData(
        new Blogpost
        {
            Id = 1,
            Titel = "My Coding Journey",
            Inhoud = "My experience learning programming and developing my skills as an HBO-ICT student. During my studies, I have worked with Java, object-oriented programming and web development.",
            Publicatiedatum = new DateTime(2026, 11, 25)
        },
        new Blogpost
        {
            Id = 2,
            Titel = "Drawing & Creativity",
            Inhoud = "Drawing is one of my hobbies and gives me a way to express my creativity outside of programming.",
            Publicatiedatum = new DateTime(2026, 11, 28)
        }
    );
}
}
