using HtmlAgilityPack;

namespace bakalari_public.Functions;

public class Options
{
    private readonly Base _baseThing = Base.Instance();
    public void Get(string type, string nodeId)
    {
        HtmlDocument doc = _baseThing.Doc;
        var selectNode = doc.DocumentNode.SelectNodes($"//select[@id='{nodeId}']");

        if (selectNode.Count > 0)
        {
            Console.Clear();
            Console.WriteLine($"{type}:");

            var options = selectNode[0].SelectNodes(".//option");
            foreach (var option in options)
            {
                if (option.GetAttributeValue("value", null) != null)
                {
                    var value = option.GetAttributeValue("value", "default");
                    var text = HtmlEntity.DeEntitize(option.InnerText.Trim());

                    switch (type)
                    {
                        case "Rooms":
                            _baseThing.Rooms.Add(text, value);
                            break;
                        case "Classes":
                            value = value.Replace(".", "");
                            _baseThing.Classes.Add(text, value);
                            break;
                        case "Teachers":
                            _baseThing.Teachers.Add(text, value);
                            break;
                    }
                }
            }
        }
    }

    public void SearchForOption(string type, string option)
    {
        if (string.IsNullOrWhiteSpace(option))
        {
            Console.WriteLine("Empty search text!");
            Console.ReadLine();
            return;
        }

        switch (type)
        {
            case "room":
            {
                var matches = _baseThing.Rooms
                    .Where(kv => kv.Key.Contains(option, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();

                if (matches.Count == 0)
                {
                    Console.WriteLine("Room not found!");
                }
                else
                {
                    Console.WriteLine($"Found {matches.Count} room(s):");
                    foreach (var kv in matches)
                        Console.WriteLine($"{kv.Value} - {kv.Key}");
                }

                Console.ReadLine();
                break;
            }

            case "class":
            {
                var matches = _baseThing.Classes
                    .Where(kv => kv.Key.Contains(option, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();

                if (matches.Count == 0)
                {
                    Console.WriteLine("Class not found!");
                }
                else
                {
                    Console.WriteLine($"Found {matches.Count} class(es):");
                    foreach (var kv in matches)
                        Console.WriteLine($"{kv.Value} - {kv.Key}");
                }

                Console.ReadLine();
                break;
            }

            case "teacher":
            {
                var matches = _baseThing.Teachers
                    .Where(kv => kv.Key.Contains(option, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();

                if (matches.Count == 0)
                {
                    Console.WriteLine("Teacher not found!");
                }
                else
                {
                    Console.WriteLine($"Found {matches.Count} teacher(s):");
                    foreach (var kv in matches)
                        Console.WriteLine($"{kv.Value} - {kv.Key}");
                }

                Console.ReadLine();
                break;
            }
        }
    }
}