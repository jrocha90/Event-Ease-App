using System.ComponentModel.DataAnnotations;

public class RegisterModel
{
    [Required]
    [StringLength(100)]
    public string Name {get; set;} = "";

    [Required]
    [EmailAddress]
    public string Email {get; set;} = "";
}