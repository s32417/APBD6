using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD6.Models;

[Table("Rooms")]
public class Room
{
    [Key]
    [MaxLength(4)]
    public string Id { get; set; } = string.Empty;

    public int WardId { get; set; }

    public bool HasTv { get; set; }

    [ForeignKey(nameof(WardId))]
    public Ward Ward { get; set; } = null!;

    public List<Bed> Beds { get; set; } = new List<Bed>();
}
