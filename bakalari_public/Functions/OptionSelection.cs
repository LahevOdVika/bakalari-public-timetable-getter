namespace bakalari_public.Functions;

public class OptionSelection
{
    private Base _baseThing = Base.Instance();
    
    public void OnlyShow()
    {
        Console.Clear();
        Console.WriteLine("Rooms:");
        foreach (var room in _baseThing.Rooms)
        {
            Console.WriteLine($"{room.Value} - {room.Key}");
        }
        
        Console.WriteLine("Classes:");
        foreach (var @class in _baseThing.Classes)
        {
            Console.WriteLine($"{@class.Value} - {@class.Key}");
        }
        
        Console.WriteLine("Teachers:");
        foreach (var teacher in _baseThing.Teachers)
        {
            Console.WriteLine($"{teacher.Value} - {teacher.Key}");
        }

        Console.ReadLine();
        Console.ReadLine();
    }

    private void PrintMenu(Dictionary<string, string> values, int index, string type)
    {
        Console.Clear();
        Console.WriteLine($"Choose a {type}:");
        for (int i = 0; i < values.Count; i++)
        {
            if (i == index)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"-> {values.ElementAt(i).Key}");
                Console.ResetColor();
            } else {
                Console.WriteLine($"{values.ElementAt(i).Key}");
            }
        }
    }
    
    public string PickOne(string? option = null)
    {
        int index = 0;
        Dictionary<string, string> values = new();
        
        switch (option)
        {
            case null:
                values = _baseThing.Options;
                PrintMenu(values, index, "option");
                break;
            case "period":
                values = _baseThing.Periods;
                PrintMenu(values, index, "period");
                break;
            case "room":
                values = _baseThing.Rooms;
                PrintMenu(values, index, "room");
                break;
            case "teacher":
                values = _baseThing.Teachers;
                PrintMenu(values, index, "teacher");
                break;
            case "class":
                PrintMenu(values, index, "class");
                values = _baseThing.Classes;
                break;
        }
        
        while (true)
        {
            var key = Console.ReadKey().Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    if (index > 0)
                    {
                        index--;
                        PrintMenu(values, index, "room");
                    }
                    break;
                case ConsoleKey.DownArrow:
                    if (index < values.Count - 1)
                    {
                        index++;
                        PrintMenu(values, index, "room");
                    }
                    break;
                case ConsoleKey.Enter:
                    return values.ElementAt(index).Value;
            }
        }
    }
}