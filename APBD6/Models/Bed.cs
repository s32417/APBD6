using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD6.Models;

[Table("Beds")]
public class Bed
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [Required]
    [MaxLength(4)]
    public string RoomId { get; set; } = string.Empty;

    public int BedTypeId { get; set; }

    [ForeignKey(nameof(RoomId))]
    public Room Room { get; set; } = null!;

    [ForeignKey(nameof(BedTypeId))]
    public BedType BedType { get; set; } = null!;

    public List<BedAssignment> BedAssignments { get; set; } = new List<BedAssignment>();
}
