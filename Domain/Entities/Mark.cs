namespace Domain.Entities
{
    public record Mark(
        int StudentId,
        int CourseId,
        DateTime Date,
        uint Value,
        bool ReadOnly
    );
}