namespace CGPTProgressReviewer.Domain.Entities;

public class ProgressEntry
{
    public int Id { get; private set; }

    public DateTimeOffset Date { get; private set; }

    public string Topic { get; private set; } = string.Empty;

    public int DurationMinutes { get; private set; }

    public string Source { get; private set; } = string.Empty;

    public List<StudyMaterial> StudyMaterials { get; private set; } = [];

    public ProgressEntry(
        DateTimeOffset date,
        string topic,
        int durationMinutes,
        string source)
    {
        if (string.IsNullOrWhiteSpace(topic))
            throw new ArgumentException(
                "Topic is required.",
                nameof(topic));

        if (durationMinutes <= 0)
            throw new ArgumentException(
                "Duration must be greater than zero.",
                nameof(durationMinutes));

        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException(
                "Source is required.",
                nameof(source));

        Date = date;
        Topic = topic;
        DurationMinutes = durationMinutes;
        Source = source;
    }
}