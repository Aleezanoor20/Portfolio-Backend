using System.ComponentModel.DataAnnotations;

public class CreateProjectDto
{
    [Required]
    [MinLength(2)]
    public string Titel { get; set; }

    [Required]
    public string Beschrijving { get; set; }

    [Required]
    public string Categorie { get; set; }

    [Required]
    [Url]
    public string GitHubUrl { get; set; }

    public DateTime Datum { get; set; }
}