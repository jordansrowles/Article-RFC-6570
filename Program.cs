using UriTemplatesDemo;

Console.WriteLine("RFC 6570 URI Template Expander Demo");
Console.WriteLine("===================================");
Console.WriteLine();

var expander = new UriTemplateExpander();

// Example 1: Simple string expansion
Console.WriteLine("Example 1: Simple string expansion");
var template1 = "https://api.example.com/users/{id}";
var values1 = new Dictionary<string, object?>
{
    ["id"] = 42
};
Console.WriteLine($"Template: {template1}");
Console.WriteLine($"Values: id=42");
Console.WriteLine($"Result: {expander.Expand(template1, values1)}");
Console.WriteLine();

// Example 2: Multiple variables
Console.WriteLine("Example 2: Multiple variables");
var template2 = "https://api.example.com/repos/{owner}/{repo}";
var values2 = new Dictionary<string, object?>
{
    ["owner"] = "dotnet",
    ["repo"] = "runtime"
};
Console.WriteLine($"Template: {template2}");
Console.WriteLine($"Values: owner=dotnet, repo=runtime");
Console.WriteLine($"Result: {expander.Expand(template2, values2)}");
Console.WriteLine();

// Example 3: Reserved string expansion
Console.WriteLine("Example 3: Reserved string expansion (+)");
var template3 = "https://api.example.com/search/{+query}";
var values3 = new Dictionary<string, object?>
{
    ["query"] = "foo/bar?baz"
};
Console.WriteLine($"Template: {template3}");
Console.WriteLine($"Values: query=foo/bar?baz");
Console.WriteLine($"Result: {expander.Expand(template3, values3)}");
Console.WriteLine();

// Example 4: Query string expansion
Console.WriteLine("Example 4: Query string expansion (?)");
var template4 = "https://api.example.com/users{?page,limit,status}";
var values4 = new Dictionary<string, object?>
{
    ["page"] = 2,
    ["limit"] = 50,
    ["status"] = "active"
};
Console.WriteLine($"Template: {template4}");
Console.WriteLine($"Values: page=2, limit=50, status=active");
Console.WriteLine($"Result: {expander.Expand(template4, values4)}");
Console.WriteLine();

// Example 5: Path segment expansion
Console.WriteLine("Example 5: Path segment expansion (/)");
var template5 = "https://api.example.com/files{/path*}";
var values5 = new Dictionary<string, object?>
{
    ["path"] = "documents/2024"
};
Console.WriteLine($"Template: {template5}");
Console.WriteLine($"Values: path=documents/2024");
Console.WriteLine($"Result: {expander.Expand(template5, values5)}");
Console.WriteLine();

// Example 6: Label expansion with dot prefix
Console.WriteLine("Example 6: Label expansion (.)");
var template6 = "https://api.example.com/resource{.format}";
var values6 = new Dictionary<string, object?>
{
    ["format"] = "json"
};
Console.WriteLine($"Template: {template6}");
Console.WriteLine($"Values: format=json");
Console.WriteLine($"Result: {expander.Expand(template6, values6)}");
Console.WriteLine();

// Example 7: GitHub API style
Console.WriteLine("Example 7: GitHub API style");
var template7 = "https://api.github.com/repos/{owner}/{repo}/issues{?page,per_page,state}";
var values7 = new Dictionary<string, object?>
{
    ["owner"] = "microsoft",
    ["repo"] = "typescript",
    ["page"] = 1,
    ["per_page"] = 30,
    ["state"] = "open"
};
Console.WriteLine($"Template: {template7}");
Console.WriteLine($"Values: owner=microsoft, repo=typescript, page=1, per_page=30, state=open");
Console.WriteLine($"Result: {expander.Expand(template7, values7)}");
Console.WriteLine();

// Example 8: Missing values
Console.WriteLine("Example 8: Missing values (undefined variables are omitted)");
var template8 = "https://api.example.com/users{?name,email,status}";
var values8 = new Dictionary<string, object?>
{
    ["name"] = "Jordan"
    // email and status are missing
};
Console.WriteLine($"Template: {template8}");
Console.WriteLine($"Values: name=Jordan");
Console.WriteLine($"Result: {expander.Expand(template8, values8)}");
Console.WriteLine();

// Example 9: Fragment expansion
Console.WriteLine("Example 9: Fragment expansion (#)");
var template9 = "https://docs.example.com/api{#section}";
var values9 = new Dictionary<string, object?>
{
    ["section"] = "authentication"
};
Console.WriteLine($"Template: {template9}");
Console.WriteLine($"Values: section=authentication");
Console.WriteLine($"Result: {expander.Expand(template9, values9)}");
Console.WriteLine();

// Example 10: Path parameter expansion
Console.WriteLine("Example 10: Path parameter expansion (;)");
var template10 = "https://api.example.com/search{;q,lang,sort}";
var values10 = new Dictionary<string, object?>
{
    ["q"] = "openapi",
    ["lang"] = "en",
    ["sort"] = "relevance"
};
Console.WriteLine($"Template: {template10}");
Console.WriteLine($"Values: q=openapi, lang=en, sort=relevance");
Console.WriteLine($"Result: {expander.Expand(template10, values10)}");
Console.WriteLine();

Console.WriteLine("Demo completed successfully!");
