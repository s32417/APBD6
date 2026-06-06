using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD6.Models;

[Table("BedAssignments")]
public class BedAssignment
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(11)]
    public string PatientPesel { get; set; } = string.Empty;

    public int BedId { get; set; }

    [Column("From")]
    public DateTime From { get; set; }

    [Column("To")]
    public DateTime? To { get; set; }

    [ForeignKey(nameof(PatientPesel))]
    public Patient Patient { get; set; } = null!;

    [ForeignKey(nameof(BedId))]
    public Bed Bed { get; set; } = null!;
}
