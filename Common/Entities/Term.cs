using System.ComponentModel.DataAnnotations;

namespace Common.Entities;

public class Term
{
    [Key]
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Name { get; set; } = null!;
}
