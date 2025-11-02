using System.Collections.Generic;
using System.Linq;

public class Selector
{
    public string TagName { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public List<string> Classes { get; set; } = new();

    public Selector? Parent { get; set; }
    public Selector? Child { get; set; }

    public static Selector Parse(string query)
    {
        var parts = query.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
        Selector? root = null;
        Selector? current = null;

        foreach (var part in parts)
        {
            var sel = new Selector();

            var tagPart = part.Split(new[] { '#', '.' }, 2)[0];
            if (!string.IsNullOrEmpty(tagPart)) sel.TagName = tagPart;

            if (part.Contains('#'))
                sel.Id = part.Split('#')[1].Split('.')[0];

            if (part.Contains('.'))
                sel.Classes = part.Split('.').Skip(1).Select(x => x.Split('#')[0]).ToList();

            if (root == null)
                root = sel;
            else
            {
                current!.Child = sel;
                sel.Parent = current;
            }

            current = sel;
        }

        return root!;
    }
}
