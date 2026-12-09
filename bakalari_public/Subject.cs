using System.Text.Json.Serialization;

namespace bakalari_public;

public class Subject
{
    [JsonPropertyName("subjecttext")]
    public string subject {get; set;}
        
    [JsonPropertyName("teacher")]
    public string teacher {get; set;}
        
    [JsonPropertyName("room")]
    public string room {get; set;}
        
    [JsonPropertyName("changeinfo")]
    public string changeInfo {get; set;}
}