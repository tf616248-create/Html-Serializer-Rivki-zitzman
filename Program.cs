using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string html = await HtmlLoader.Load("https://example.com");

        var parser = new HtmlParser();
        HtmlElement root = parser.Parse(html);

        var selector = Selector.Parse("div#main.content .box");
        List<HtmlElement> matches = root.Query(selector);

        Console.WriteLine($"נמצאו {matches.Count} תוצאות:");
        foreach (var el in matches)
            Console.WriteLine(el);
    }
}
