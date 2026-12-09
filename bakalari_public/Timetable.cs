namespace bakalari_public;

public class Timetable
{
    public List<Day> days { get; } = new();

    public void AddDay(Day day)
    {
        days.Add(day);
    }
}