namespace CGPTProgressReviewer.Domain.Entities;

public class ProgressEntry
{
    public int Id { get; set; }

    public DateTimeOffset Date { get; set; }
    public string Topic { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public string Source { get; set; } = string.Empty;

    public List<StudyMaterial> StudyMaterials { get; set; } = [];
}