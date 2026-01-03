# RFC 6570 URI Template Expander Demo

This is a working C# implementation of RFC 6570 URI template expansion.

## What This Demonstrates

1. **URI Template Parsing** - Parses RFC 6570 compliant URI templates
2. **Variable Expansion** - Expands templates with runtime values
3. **Multiple Operator Types** - Supports all RFC 6570 operators:
   - Simple expansion: `{var}`
   - Reserved expansion: `{+var}`
   - Fragment expansion: `{#var}`
   - Label expansion: `{.var}`
   - Path segment expansion: `{/var}`
   - Path parameter expansion: `{;var}`
   - Query expansion: `{?var}`
   - Query continuation: `{&var}`

## Running the Application

```bash
dotnet run
```

### Example Output

```
RFC 6570 URI Template Expander Demo
===================================

Example 1: Simple string expansion
Template: https://api.example.com/users/{id}
Values: id=42
Result: https://api.example.com/users/42

Example 2: Multiple variables
Template: https://api.example.com/repos/{owner}/{repo}
Values: owner=dotnet, repo=runtime
Result: https://api.example.com/repos/dotnet/runtime

Example 3: Reserved string expansion (+)
Template: https://api.example.com/search/{+query}
Values: query=foo/bar?baz
Result: https://api.example.com/search/foo/bar?baz

Example 4: Query string expansion (?)
Template: https://api.example.com/users{?page,limit,status}
Values: page=2, limit=50, status=active
Result: https://api.example.com/users?page=2&limit=50&status=active
```

## Supported Features

- ✓ Simple variable expansion
- ✓ Reserved character expansion (`+`)
- ✓ Fragment identifiers (`#`)
- ✓ Label expansion with dot-prefix (`.`)
- ✓ Path segments (`/`)
- ✓ Path-style parameters (`;`)
- ✓ Query strings (`?`)
- ✓ Query continuation (`&`)
- ✓ Variable modifiers (max length `:n`)
- ✓ URL encoding for non-reserved expansions
- ✓ Graceful handling of missing values

## Files

- `Program.cs` - Demo application with multiple examples
- `UriTemplateExpander.cs` - Core URI template expansion implementation

## Real-World Use Cases

This implementation can be used for:
- Building HATEOAS APIs with discoverable links
- Pagination templates: `{?page,limit}`
- Filtering templates: `{?status,from,to}`
- Search templates: `{?q,sort,order}`
- Resource templates: `/repos/{owner}/{repo}/issues{?state}`

## Limitations

This is a simplified implementation for demonstration purposes. For production use, consider:
- Using a battle-tested library like `Tavis.UriTemplates`
- Adding validation for RFC 6570 compliance
- Supporting explode modifier (`*`) for arrays
- Handling composite values (arrays/objects)
- Input sanitization for security

## Extension Ideas

- Add template parsing validation
- Support for array values with explode modifier
- Support for object/map expansion
- Template extraction (reverse operation)
- Security hardening (injection prevention)
