namespace bakalari_public;

public class Day
{
    public string day {get; set;}
    public string date {get; set;}
    public List<Subject> subjects { get; } = new();

    public void AddSubject(Subject subject)
    {
        subjects.Add(subject);
    }
}