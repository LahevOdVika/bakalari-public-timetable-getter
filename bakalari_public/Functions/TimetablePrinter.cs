using System.Text.Json;
using HtmlAgilityPack;

namespace bakalari_public.Functions;

public class TimetablePrinter
{
    private readonly Timetable _timetable = new();
    public void PrintTimetable()
    {
        var timetableDoc = Base.Instance().TimetableDoc;
        var selectNode = timetableDoc.DocumentNode.SelectNodes("//div[contains(@class,'bk-timetable-row')]");
        
        if (selectNode.Count > 0)
        {
            foreach (var row in selectNode)
            {
                Day day = new Day();
                day.day = HtmlEntity.DeEntitize(row.SelectNodes(".//span[contains(@class,'bk-day-day')]")[0].InnerText.Trim());
                day.date = row.SelectNodes(".//span[contains(@class,'bk-day-date')]")[0].InnerText.Trim();

                var cells = row.SelectNodes(".//div[contains(@class,'bk-timetable-cell')]");
                foreach (var cell in cells)
                {
                    var nodes = cell.SelectNodes(".//div[contains(@class,'day-item-hover')]");

                    if (nodes != null)
                    {
                        foreach (var node in nodes)
                        {
                            string detail = node.GetAttributeValue("data-detail", null);

                            if (!string.IsNullOrEmpty(detail))
                            {
                                detail = HtmlEntity.DeEntitize(detail);
                                var subject = JsonSerializer.Deserialize<Subject>(detail);
                                day.AddSubject(subject!);       
                            }
                        }
                    }
                }
                
                _timetable.AddDay(day);
            }
            foreach (var day in _timetable.days)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{day.day} - {day.date}");
                Console.ResetColor();
                
                foreach (var subject in day.subjects)
                {
                    Console.WriteLine($" - {subject.subject} | Teacher: {subject.teacher} | Room {subject.room} | Change Info: {subject.changeInfo}");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("No timetable found!");
            Console.ReadLine();
        }
    }
}