using HtmlAgilityPack;

namespace bakalari_public;

public class Base
{
    private string? Baseurl { get; set; }
    private HtmlWeb Web { get; } = new();
    public HtmlDocument? Doc { get; private set; }
    public HtmlDocument? TimetableDoc { get; private set; }
    private static readonly Base _Instance = new();
    public Dictionary<string, string> Rooms { get; } = new();
    public Dictionary<string, string> Classes { get; } = new();
    public Dictionary<string, string> Teachers { get; } = new();
    public Dictionary<string, string> Periods { get; } = new()
    {
        {"actual", "actual"},
        {"next", "next"},
        {"permanent", "permanent"}
    };

    public Dictionary<string, string> Options { get; } = new()
    {
        { "room", "room" },
        { "teacher", "teacher" },
        { "class", "class" }
    };
    
    private Base() {}

    public static Base Instance()
    {
        return _Instance;
    }

    public static void SetBaseUrl(string url)
    {
        _Instance.Baseurl = url;
    }

    public void LoadDataDoc()
    {
        _Instance.Doc = _Instance.Web.Load($"{Baseurl}/timetable/public");
    }
    
    public void LoadTimetableDoc(string option, string value, string period)
    {
        _Instance.TimetableDoc = null;
        _Instance.TimetableDoc = _Instance.Web.Load($"{Baseurl}/timetable/public/{period}/{option}/{value}");
    }
}