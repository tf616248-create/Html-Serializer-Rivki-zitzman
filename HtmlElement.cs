using System.Collections.Generic;
using System.Linq;

public class HtmlElement
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public List<KeyValuePair<string, string>> Attributes { get; set; } = new();
    public List<string> Classes { get; set; } = new();
    public string InnerHtml { get; set; } = string.Empty;

    public HtmlElement? Parent { get; set; }
    public List<HtmlElement> Children { get; } = new();

    public override string ToString() =>
        $"<{Name}{(!string.IsNullOrEmpty(Id) ? $" id='{Id}'" : "")}>";

    public IEnumerable<HtmlElement> Descendants()
    {
        var queue = new Queue<HtmlElement>(Children);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;
            foreach (var child in current.Children)
                queue.Enqueue(child);
        }
    }

    public IEnumerable<HtmlElement> Ancestors()
    {
        var p = Parent;
        while (p != null)
        {
            yield return p;
            p = p.Parent;
        }
    }

    public void ExtractIdAndClasses()
    {
        var idAttr = Attributes.FirstOrDefault(attr => attr.Key == "id");
        if (!string.IsNullOrEmpty(idAttr.Value))
            Id = idAttr.Value;

        var classAttr = Attributes.FirstOrDefault(attr => attr.Key == "class");
        if (!string.IsNullOrEmpty(classAttr.Value))
            Classes = classAttr.Value.Split(' ', System.StringSplitOptions.RemoveEmptyEntries).ToList();
    }
}
