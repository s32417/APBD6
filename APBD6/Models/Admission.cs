using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD6.Models;

[Table("Admissions")]
public class Admission
{
    [Key]
    public int Id { get; set; }

    public DateTime AdmissionDate { get; set; }

    public DateTime? DischargeDate { get; set; }

    [Required]
    [MaxLength(11)]
    public string PatientPesel { get; set; } = string.Empty;

    public int WardId { get; set; }

    [ForeignKey(nameof(PatientPesel))]
    public Patient Patient { get; set; } = null!;

    [ForeignKey(nameof(WardId))]
    public Ward Ward { get; set; } = null!;
}
