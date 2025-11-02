using System.IO;
using System.Text.Json;

public class HtmlHelper
{
    private static HtmlHelper? _instance;
    public static HtmlHelper Instance => _instance ??= new HtmlHelper();

    public string[] AllTags { get; }
    public string[] SelfClosingTags { get; }

    private HtmlHelper()
    {
        // הקפד לשים את הקבצים בתיקיית output (Copy to Output Directory = Always)
        AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("all-tags.json"))!;
        SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("self-closing-tags.json"))!;
    }
}
