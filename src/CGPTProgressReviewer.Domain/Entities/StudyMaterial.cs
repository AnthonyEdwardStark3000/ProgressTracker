namespace CGPTProgressReviewer.Domain.Entities;

public class StudyMaterial
{
    public int Id { get; set; }

    public int ProgressEntryId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}