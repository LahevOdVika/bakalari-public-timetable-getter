using bakalari_public;
using bakalari_public.Functions;

//Menu items
string[] menuItems = ["Set base url", "Get options", "Search option", "Get timetable"];

int index = 0;

//Sets the base url
var setUrl = new SetBaseUrl();
setUrl.SetUrl();

var selection = new OptionSelection();

//Loads the data from the API
var @base = Base.Instance();
@base.LoadDataDoc();

//Extracts options from the downloaded data
var printOptions = new Options();
printOptions.Get("Rooms", "selectedRoom");
printOptions.Get("Teachers", "selectedTeacher");
printOptions.Get("Classes", "selectedClass");

//Searches for an option in the API
void Search()
{
    Console.Clear();
    
    String option = null;
    String value = null;
    
    while (option == null)
    {
        Console.WriteLine("Enter option name: (Room, Teacher, Class)");
        option = Console.ReadLine().ToLower();
    }
    
    while (value == null)
    {
        Console.WriteLine("Enter the value: (G1A, 001, first_name last_name)");
        value = Console.ReadLine().ToLower();
    }
    
    printOptions.SearchForOption(option, value);
}

//Gets the timetable from the API
void GetTimetable()
{
    Console.Clear();
    
    Console.WriteLine("Select an option:");
    String option = selection.PickOne();
    
    Console.WriteLine("Select a value:");
    String value = selection.PickOne(option);
    
    Console.WriteLine("Select a period:");
    String period = selection.PickOne("period");

    @base.LoadTimetableDoc(option, value, period);

    var timetablePrinter = new TimetablePrinter();
    timetablePrinter.PrintTimetable();
}

//What happens when you press enter on a menu item
void Submit()
{
    switch (index)
    {
        case 0:
            setUrl.SetUrl();
            break;
        case 1:
            selection.OnlyShow();
            break;
        case 2:
            Search();
            break;
        case 3:
            GetTimetable();
            break;
    }
}

//Prints the menu
void PrintMenu()
{
    Console.Clear();
    Console.WriteLine("Choose an option:");
    for (int i = 0; i < menuItems.Length; i++)
    {
        if (i == index)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"-> {menuItems[i]}");
            Console.ResetColor();
        } else {
            Console.WriteLine($"{menuItems[i]}");
        }
    }
}
PrintMenu();

//Navigation throughout the menu
while (true)
{
    var key = Console.ReadKey().Key;
    switch (key)
    {
        case ConsoleKey.UpArrow:
            if (index > 0)
            {
                index--;
                PrintMenu();
            }
            break;
        case ConsoleKey.DownArrow:
            if (index < menuItems.Length - 1)
            {
                index++;
                PrintMenu();
            }
            break;
        case ConsoleKey.Enter:
            Submit();
            PrintMenu();
            break;
    }
}