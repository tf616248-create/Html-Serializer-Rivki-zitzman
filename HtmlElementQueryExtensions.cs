using System.Collections.Generic;
using System.Linq;

public static class HtmlElementQueryExtensions
{
    public static List<HtmlElement> Query(this HtmlElement element, Selector selector)
    {
        var result = new HashSet<HtmlElement>();
        FindMatches(element, selector, result);
        return result.ToList();
    }

    private static void FindMatches(HtmlElement element, Selector selector, HashSet<HtmlElement> result)
    {
        var matches = element.Descendants()
            .Where(e => Matches(e, selector))
            .ToList();

        if (selector.Child == null)
        {
            foreach (var m in matches)
                result.Add(m);
        }
        else
        {
            foreach (var m in matches)
                FindMatches(m, selector.Child, result);
        }
    }

    private static bool Matches(HtmlElement elem, Selector sel)
    {
        if (!string.IsNullOrEmpty(sel.TagName) &&
            !string.Equals(elem.Name, sel.TagName, System.StringComparison.OrdinalIgnoreCase))
            return false;

        if (!string.IsNullOrEmpty(sel.Id) && elem.Id != sel.Id)
            return false;

        if (sel.Classes.Any() && !sel.Classes.All(c => elem.Classes.Contains(c)))
            return false;

        return true;
    }
}
