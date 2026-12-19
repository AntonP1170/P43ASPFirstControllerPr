using System.ComponentModel.DataAnnotations;

namespace FirstControllersPr.Models;

public class Item
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}