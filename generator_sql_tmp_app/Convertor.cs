namespace generator_sql_tmp_app;

public class Convertor
{
    private readonly string _text;
    private readonly TagRegistry _registry;

    public Convertor(string text)
    {
        _text = Preprocessor.ApplySets(text); 
        _registry = new TagRegistry();
    }

    public TagRegistry Registry => _registry;

    public string Render()
    {
        var tokens = Tokenizer.Tokenize(_text);
        Tokenizer.StripBlockTagLines(tokens, _registry);
        var queue = new Queue<Token>(tokens);
        var root = Parser.ParseBlock(queue, _registry);
        var ctx = new Context();
        return root.Render(ctx);
    }
}

// ─── TOKEN ────────────────────────────────────────────────────────────────────

public enum TokenType { Text, Tag }

public class Token
{
    public TokenType Type { get; set; }
    public string Value { get; set; } = "";   // raw text
    public string Name { get; set; } = "";    // tag name  e.g. "loop", "/loop"
    public string[] Args { get; set; } = [];  // tag args  e.g. ["i","1","10"]
}

// ─── TOKENIZER ────────────────────────────────────────────────────────────────

public static class Tokenizer
{
    public static List<Token> Tokenize(string input)
    {
        var tokens = new List<Token>();
        int pos = 0;

        while (pos < input.Length)
        {
            int openIdx = input.IndexOf("{{", pos, StringComparison.Ordinal);

            if (openIdx == -1)
            {
                tokens.Add(new Token { Type = TokenType.Text, Value = input[pos..] });
                break;
            }

            if (openIdx > pos)
                tokens.Add(new Token { Type = TokenType.Text, Value = input[pos..openIdx] });

            int closeIdx = input.IndexOf("}}", openIdx + 2, StringComparison.Ordinal);
            if (closeIdx == -1)
                throw new Exception($"Unclosed '{{{{' at position {openIdx}");

            string inner = input[(openIdx + 2)..closeIdx].Trim();
            string[] parts = inner.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            tokens.Add(new Token
            {
                Type = TokenType.Tag,
                Value = inner,
                Name  = parts[0],
                Args  = parts.Length > 1 ? parts[1..] : []
            });

            pos = closeIdx + 2;
        }

        return tokens;
    }

    /// <summary>
    /// Post-process pass: remove the newlines on the same line as block tags.
    ///
    /// OPEN tag  e.g. {{loop i 1 10}}:
    ///   - strip trailing newline from text BEFORE  (rest of that line)
    ///   - strip leading  newline from text AFTER   (tag's own line-break)
    ///
    /// CLOSE tag  e.g. {{/loop}}:
    ///   - strip trailing newline from text BEFORE  (tag's own line-break)
    ///   - do NOT touch text after — that belongs to the next content line
    /// </summary>
    public static void StripBlockTagLines(List<Token> tokens, TagRegistry registry)
    {
        for (int i = 0; i < tokens.Count; i++)
        {
            var t = tokens[i];
            if (t.Type != TokenType.Tag) continue;

            string logicalName = t.Name.TrimStart('/');
            if (!registry.IsBlockTag(logicalName)) continue;

            bool isClose = registry.IsCloseTag(t.Name);

            // Only open tags strip surrounding newlines.
            // Close tags strip nothing — their trailing \n is the iteration separator.
            if (!isClose)
            {
                // strip the newline at end of text before this open tag
                if (i > 0 && tokens[i - 1].Type == TokenType.Text)
                    tokens[i - 1].Value = StripTrailingNewline(tokens[i - 1].Value);

                // strip the newline at start of text after this open tag
                if (i < tokens.Count - 1 && tokens[i + 1].Type == TokenType.Text)
                    tokens[i + 1].Value = StripLeadingNewline(tokens[i + 1].Value);
            }
        }
    }

    // Strips the trailing newline ONLY if the last line contains nothing but whitespace
    // (i.e. the block tag is alone on its own line).
    //
    // "content\n   \n"  →  "content\n"   ← tag on its own line, strip it
    // "content\n"       →  "content\n"   ← tag follows real content, keep
    private static string StripTrailingNewline(string s)
    {
        int end = s.Length - 1;

        // must end with \n
        if (end < 0 || s[end] != '\n') return s;
        end--;
        if (end >= 0 && s[end] == '\r') end--;  // handle \r\n

        // walk back over horizontal whitespace on this last line
        int scan = end;
        while (scan >= 0 && (s[scan] == ' ' || s[scan] == '\t')) scan--;

        // tag is alone on its line only if we hit a newline or the start of string
        if (scan < 0 || s[scan] == '\n' || s[scan] == '\r')
            return scan < 0 ? "" : s[..(scan + 1)];

        // the last line has real content — don't strip
        return s;
    }

    // "\n    next text"  →  "next text"   (also handles \r\n)
    private static string StripLeadingNewline(string s)
    {
        int start = 0;

        if (start < s.Length && s[start] == '\r') start++;
        if (start < s.Length && s[start] == '\n') start++;

        // eat indent spaces/tabs that follow the newline
        while (start < s.Length && (s[start] == ' ' || s[start] == '\t')) start++;

        return start >= s.Length ? "" : s[start..];
    }
}

// ─── CONTEXT ─────────────────────────────────────────────────────────────────

public class Context
{
    private readonly Dictionary<string, object> _vars;

    public Context() => _vars = new();

    private Context(Dictionary<string, object> vars) => _vars = new(vars);

    public void Set(string key, object value) => _vars[key] = value;

    public object? Get(string key) => _vars.TryGetValue(key, out var v) ? v : null;

    public bool TryGet(string key, out object? value) => _vars.TryGetValue(key, out value);

    /// <summary>Creates a child scope that inherits parent variables.</summary>
    public Context CreateChild() => new(_vars);
}

// ─── NODES ───────────────────────────────────────────────────────────────────

public abstract class Node
{
    public List<Node> Children { get; } = [];
    public abstract string Render(Context ctx);
}

public class BlockNode : Node
{
    public void Add(Node node) => Children.Add(node);

    public override string Render(Context ctx)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var child in Children)
            sb.Append(child.Render(ctx));
        return sb.ToString();
    }
}

public class TextNode : Node
{
    private readonly string _text;
    public TextNode(string text) => _text = text;
    public override string Render(Context ctx) => _text;
}

public class VariableNode : Node
{
    private readonly string _name;
    public VariableNode(string name) => _name = name;

    public override string Render(Context ctx)
    {
        if (ctx.TryGet(_name, out var val) && val != null)
            return val.ToString()!;
        throw new Exception($"Variable '{_name}' is not defined in current context.");
    }
}

public class LoopNode : Node
{
    private readonly string _varName;
    private readonly int _from;
    private readonly int _to;

    public LoopNode(string[] args)
    {
        if (args.Length < 3)
            throw new Exception("loop requires 3 args: varName from to  →  {{loop i 1 10}}");

        _varName = args[0];
        _from    = int.Parse(args[1]);
        _to      = int.Parse(args[2]);
    }

    public override string Render(Context ctx)
    {
        var sb = new System.Text.StringBuilder();

        for (int i = _from; i <= _to; i++)
        {
            var child = ctx.CreateChild();
            child.Set(_varName, i);
            child.Set("__first", i == _from);
            child.Set("__last",  i == _to);
            child.Set("__index", i);

            foreach (var node in Children)
                sb.Append(node.Render(child));
        }

        return sb.ToString();
    }
}

/// <summary>Renders children on every iteration EXCEPT the first.</summary>
public class ExceptFirstLoopNode : Node
{
    public override string Render(Context ctx)
    {
        if (ctx.TryGet("__first", out var v) && v is bool isFirst && isFirst)
            return "";

        var sb = new System.Text.StringBuilder();
        foreach (var node in Children)
            sb.Append(node.Render(ctx));
        return sb.ToString();
    }
}

/// <summary>Renders children only on the last iteration.</summary>
public class LastLoopNode : Node
{
    public override string Render(Context ctx)
    {
        if (ctx.TryGet("__last", out var v) && v is bool isLast && isLast)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var node in Children)
                sb.Append(node.Render(ctx));
            return sb.ToString();
        }
        return "";
    }
}

/// <summary>Renders children only when the named variable equals the expected value.</summary>
public class IfNode : Node
{
    private readonly string _varName;
    private readonly string _expected;

    public IfNode(string[] args)
    {
        if (args.Length < 2)
            throw new Exception("if requires 2 args: varName expectedValue  →  {{if i 5}}");
        _varName  = args[0];
        _expected = args[1];
    }

    public override string Render(Context ctx)
    {
        var val = ctx.Get(_varName)?.ToString();
        if (val != _expected) return "";

        var sb = new System.Text.StringBuilder();
        foreach (var node in Children)
            sb.Append(node.Render(ctx));
        return sb.ToString();
    }
}

/// <summary>
/// Collapses every newline (and surrounding whitespace) inside the block into a
/// single space, so the entire content renders as one line.
///
/// Example:
///   {{oneline}}
///     SELECT *
///     FROM foo
///     WHERE id = {{i}}
///   {{/oneline}}
///   →  SELECT * FROM foo WHERE id = 1
/// </summary>
public class OnelineNode : Node
{
    public override string Render(Context ctx)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var node in Children)
            sb.Append(node.Render(ctx));

        // Replace any whitespace sequence that contains at least one newline → single space
        string result = System.Text.RegularExpressions.Regex.Replace(
            sb.ToString(),
            @"[ \t]*[\r\n]+[ \t]*",
            " "
        );

        return result.Trim();
    }
}
public static class Preprocessor
{
    public static string ApplySets(string input)
    {
        var sets = new Dictionary<string, string>();

        // Match {{set key value}} at start of file (can be multiple lines)
        var setPattern = new System.Text.RegularExpressions.Regex(
            @"\{\{\s*set\s+([a-zA-Z_][a-zA-Z0-9_]*)\s+(['""]?)(.*?)\2\s*\}\}",
            System.Text.RegularExpressions.RegexOptions.Compiled
        );

        // Extract all sets
        foreach (System.Text.RegularExpressions.Match match in setPattern.Matches(input))
        {
            var key = match.Groups[1].Value;
            var val = match.Groups[3].Value;
            sets[key] = val;
        }

        // Replace references [key] with value
        string result = input;
        foreach (var kv in sets)
        {
            result = result.Replace($"[{kv.Key}]", kv.Value);
        }

        // Optionally remove the {{set ...}} lines
        result = setPattern.Replace(result, "");

        return result;
    }
}
// ─── TAG REGISTRY ─────────────────────────────────────────────────────────────

public class TagRegistry
{
    private readonly HashSet<string> _blockTags =
        ["loop", "ExceptFirstLoop", "LastLoop", "if", "oneline"];

    private readonly Dictionary<string, Func<string[], Node>> _factories = new()
    {
        ["loop"]            = args => new LoopNode(args),
        ["ExceptFirstLoop"] = _    => new ExceptFirstLoopNode(),
        ["LastLoop"]        = _    => new LastLoopNode(),
        ["if"]              = args => new IfNode(args),
        ["oneline"]         = _    => new OnelineNode(),
    };

    public bool IsBlockTag(string name) => _blockTags.Contains(name);
    public bool IsCloseTag(string name) => name.StartsWith('/');

    public Node Create(string name, string[] args)
    {
        if (_factories.TryGetValue(name, out var factory))
            return factory(args);

        // Unknown tag → treat as a variable reference
        return new VariableNode(name);
    }

    /// <summary>Register a custom tag at runtime.</summary>
    public void Register(string name, Func<string[], Node> factory, bool isBlock = false)
    {
        _factories[name] = factory;
        if (isBlock) _blockTags.Add(name);
    }
}

// ─── PARSER ──────────────────────────────────────────────────────────────────

public static class Parser
{
    /// <summary>Recursively parses a token queue into a BlockNode tree.</summary>
    public static BlockNode ParseBlock(Queue<Token> tokens, TagRegistry registry)
    {
        var block = new BlockNode();

        while (tokens.Count > 0)
        {
            var token = tokens.Peek();

            if (token.Type == TokenType.Text)
            {
                tokens.Dequeue();
                block.Add(new TextNode(token.Value));
                continue;
            }

            // Close tag → bubble up to parent call
            if (registry.IsCloseTag(token.Name))
                return block;

            tokens.Dequeue();

            if (registry.IsBlockTag(token.Name))
            {
                var node     = registry.Create(token.Name, token.Args);
                var children = ParseBlock(tokens, registry);   // ← recurse into children

                foreach (var child in children.Children)
                    node.Children.Add(child);

                // Consume the matching close tag
                if (tokens.Count > 0)
                {
                    var closeToken = tokens.Dequeue();
                    if (!registry.IsCloseTag(closeToken.Name))
                        throw new Exception(
                            $"Expected closing tag for '{token.Name}', got '{closeToken.Name}'");
                }

                block.Add(node);
            }
            else
            {
                // Self-closing: {{i}}, {{someVar}}, etc.
                block.Add(registry.Create(token.Name, token.Args));
            }
        }

        return block;
    }
}