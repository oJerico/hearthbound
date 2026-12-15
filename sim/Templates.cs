using System.Text;

namespace InheritTheWinter.Sim;

/// <summary>
/// Every line of text the simulation hands to a client is built here, from a template in
/// <c>data/templates.json</c> and recorded facts (docs/CONTRACT.md, ground rule 7). The templates were checked
/// against <see cref="TemplateCatalogue"/> when the data was read.
/// </summary>
internal sealed class Templates
{
    // Looked up by key and never walked through, so its order cannot reach an outcome.
    private readonly Dictionary<string, string> byKey;

    public Templates(Dictionary<string, string> byKey) => this.byKey = byKey;

    public bool Has(string key) => byKey.ContainsKey(key);

    /// <summary>
    /// The template with every <c>{name}</c> replaced. The code must supply every fact the catalogue lists for the
    /// template, whether or not today's wording uses it, so that the wording can start using it without a code change.
    /// </summary>
    public string Fill(string key, params (string Name, string Value)[] values)
    {
        if (TemplateCatalogue.Facts(key) is not string[] promised)
        {
            throw new InvalidOperationException($"The simulation asked for the template {key}, which its catalogue does not list.");
        }
        foreach (string fact in promised)
        {
            if (!Supplied(values, fact))
            {
                throw new InvalidOperationException($"The simulation asked for the template {key} without the fact {fact} that its catalogue promises.");
            }
        }
        if (!byKey.TryGetValue(key, out string? template))
        {
            throw new InvalidDataException($"data/templates.json has no template called {key}.");
        }
        var text = new StringBuilder(template.Length + 32);
        int at = 0;
        while (at < template.Length)
        {
            int open = template.IndexOf('{', at);
            if (open < 0)
            {
                text.Append(template, at, template.Length - at);
                break;
            }
            int close = template.IndexOf('}', open);
            if (close < 0) throw new InvalidDataException($"Template {key} opens a brace and never closes it.");
            text.Append(template, at, open - at);
            text.Append(Value(key, template.Substring(open + 1, close - open - 1), values));
            at = close + 1;
        }
        return text.ToString();
    }

    /// <summary>A finished line: the filled template, starting with a capital letter.</summary>
    public string Line(string key, params (string Name, string Value)[] values) => Sentence(Fill(key, values));

    public static string Sentence(string text) =>
        text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);

    /// <summary>"Ada", "Ada and Ben", "Ada, Ben and Cy".</summary>
    public string List(IReadOnlyList<string> items)
    {
        var text = new StringBuilder();
        for (int at = 0; at < items.Count; at++)
        {
            if (at > 0) text.Append(Fill(at == items.Count - 1 ? "list.and" : "list.comma"));
            text.Append(items[at]);
        }
        return text.ToString();
    }

    private static bool Supplied((string Name, string Value)[] values, string name)
    {
        foreach ((string Name, string Value) one in values)
        {
            if (one.Name == name) return true;
        }
        return false;
    }

    private static string Value(string key, string name, (string Name, string Value)[] values)
    {
        foreach ((string Name, string Value) one in values)
        {
            if (one.Name == name) return one.Value;
        }
        throw new InvalidDataException($"Template {key} asks for {{{name}}}, which the simulation does not supply there.");
    }
}
