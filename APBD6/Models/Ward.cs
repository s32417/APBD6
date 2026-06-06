using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD6.Models;

[Table("Wards")]
public class Ward
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public List<Room> Rooms { get; set; } = new List<Room>();
    public List<Admission> Admissions { get; set; } = new List<Admission>();
}
