using System.ComponentModel.DataAnnotations;

public class CreateBlogpostDto
{
    [Required]
    [MinLength(2)]
    public string Titel { get; set; }

    [Required]
    public string Inhoud { get; set; }

    public DateTime Publicatiedatum { get; set; }
}