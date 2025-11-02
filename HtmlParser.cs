using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class HtmlParser
{
    public HtmlElement Parse(string html)
    {
        var tagRegex = new Regex(@"<[^>]+>|[^<]+");
        var matches = tagRegex.Matches(html);

        var allTags = new HashSet<string>(HtmlHelper.Instance.AllTags, System.StringComparer.OrdinalIgnoreCase);
        var selfClosingTags = new HashSet<string>(HtmlHelper.Instance.SelfClosingTags, System.StringComparer.OrdinalIgnoreCase);

        HtmlElement root = new() { Name = "root" };
        var current = root;
        var stack = new Stack<HtmlElement>();
        stack.Push(root);

        foreach (Match match in matches)
        {
            string value = match.Value.Trim();
            if (string.IsNullOrEmpty(value))
                continue;

            if (value.StartsWith("<") && value.EndsWith(">"))
            {
                string tagContent = value.Substring(1, value.Length - 2).Trim();

                if (tagContent.StartsWith("/"))
                {
                    if (stack.Count > 1)
                        current = stack.Pop();
                    continue;
                }

                bool isSelfClosing = tagContent.EndsWith("/") ||
                    selfClosingTags.Contains(tagContent.Split(' ')[0]);

                var parts = tagContent.Split(' ', 2, System.StringSplitOptions.RemoveEmptyEntries);
                var tagName = parts[0].TrimEnd('/');
                if (!allTags.Contains(tagName))
                    continue;

                HtmlElement elem = new() { Name = tagName, Parent = current };

                if (parts.Length > 1)
                {
                    string attrs = parts[1].TrimEnd('/');
                    foreach (Match attmatch in Regex.Matches(attrs, @"(\w+)\s*=\s*(['""])(.*?)\2"))
                    {
                        var key = attmatch.Groups[1].Value;
                        var val = attmatch.Groups[3].Value;
                        elem.Attributes.Add(new(key, val));
                        if (key == "id") elem.Id = val;
                        if (key == "class")
                            elem.Classes = val.Split(' ', System.StringSplitOptions.RemoveEmptyEntries).ToList();
                    }
                }
                current.Children.Add(elem);

                if (!isSelfClosing)
                {
                    current = elem;
                    stack.Push(current);
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(value))
                    current.InnerHtml += value;
            }
        }

        return root;
    }
}
