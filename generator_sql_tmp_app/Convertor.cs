namespace generator_sql_tmp_app;
 
public class Convertor
{
    private readonly string _text;
    private readonly TagRegistry _registry;

    public Convertor(string text)
    {
        _text = text;
        _registry = new TagRegistry();
    }

    public string Render()
    {
        var tokens = Tokenizer.Tokenize(_text);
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
                // rest is plain text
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
                Name = parts[0],
                Args = parts.Length > 1 ? parts[1..] : []
            });

            pos = closeIdx + 2;
        }

        return tokens;
    }
}

// ─── CONTEXT ─────────────────────────────────────────────────────────────────

public class Context
{
    private readonly Dictionary<string, object> _vars;

    public Context()
    {
        _vars = new Dictionary<string, object>();
    }

    private Context(Dictionary<string, object> vars)
    {
        _vars = new Dictionary<string, object>(vars);
    }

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
        throw new Exception($"Variable '{{_name}}' is not defined in current context.");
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
            throw new Exception("loop requires 3 args: varName from to  e.g. {{loop i 1 10}}");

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

/// <summary>Renders its children on every iteration EXCEPT the first one.</summary>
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

/// <summary>Renders its children only on the last iteration.</summary>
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

/// <summary>Generic if-node: renders children when variable equals expected value.</summary>
public class IfNode : Node
{
    private readonly string _varName;
    private readonly string _expected;

    public IfNode(string[] args)
    {
        if (args.Length < 2)
            throw new Exception("if requires 2 args: varName expectedValue  e.g. {{if i 5}}");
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

// ─── TAG REGISTRY ─────────────────────────────────────────────────────────────

public class TagRegistry
{
    // block tags have open + close pairs → they get Children
    private readonly HashSet<string> _blockTags = ["loop", "ExceptFirstLoop", "LastLoop", "if"];

    // factory: tag name → node constructor
    private readonly Dictionary<string, Func<string[], Node>> _factories = new()
    {
        ["loop"]            = args => new LoopNode(args),
        ["ExceptFirstLoop"] = _    => new ExceptFirstLoopNode(),
        ["LastLoop"]        = _    => new LastLoopNode(),
        ["if"]              = args => new IfNode(args),
    };

    public bool IsBlockTag(string name)  => _blockTags.Contains(name);
    public bool IsCloseTag(string name)  => name.StartsWith('/');

    public Node Create(string name, string[] args)
    {
        if (_factories.TryGetValue(name, out var factory))
            return factory(args);

        // unknown tag → treat as variable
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
    /// <summary>Recursively parses tokens into a BlockNode tree.</summary>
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

            // it's a tag
            if (registry.IsCloseTag(token.Name))
                return block; // let the parent consume the close tag

            tokens.Dequeue();

            if (registry.IsBlockTag(token.Name))
            {
                // create node, then recursively parse its children
                var node = registry.Create(token.Name, token.Args);
                var children = ParseBlock(tokens, registry); // recurse ──────┐
                foreach (var child in children.Children)                       // │
                    node.Children.Add(child);                                  // │
                                                                               // │
                // consume the matching close tag  ◄──────────────────────────┘
                if (tokens.Count > 0)
                {
                    var closeToken = tokens.Dequeue();
                    if (!registry.IsCloseTag(closeToken.Name))
                        throw new Exception($"Expected closing tag for '{token.Name}', got '{closeToken.Name}'");
                }

                block.Add(node);
            }
            else
            {
                // self-closing tag like {{i}} or {{someVariable}}
                block.Add(registry.Create(token.Name, token.Args));
            }
        }

        return block;
    }
}