using System.ComponentModel.DataAnnotations;

namespace Data.Entities
{
    public class Term
    {
        [Key]
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Name { get; set; } = null!;

        public Domain.Entities.Term ToDomain() =>
            new(StartDate, EndDate, Name);
    }
}
