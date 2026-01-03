using System.Text;

namespace UriTemplatesDemo;

public enum OperatorType
{
    None,
    Reserved,       // +
    Fragment,       // #
    Label,          // .
    PathSegment,    // /
    PathParameter,  // ;
    Query,          // ?
    QueryContinuation // &
}

public class UriTemplateExpander
{
    public string Expand(string template, Dictionary<string, object?> values)
    {
        var result = new StringBuilder();
        var position = 0;
        
        while (position < template.Length)
        {
            var openBrace = template.IndexOf('{', position);
            
            if (openBrace == -1)
            {
                // No more template expressions, append rest of string
                result.Append(template[position..]);
                break;
            }
            
            // Append literal text before the expression
            result.Append(template[position..openBrace]);
            
            // Find closing brace
            var closeBrace = template.IndexOf('}', openBrace);
            if (closeBrace == -1)
            {
                throw new ArgumentException($"Unclosed template expression at position {openBrace}");
            }
            
            // Extract and expand the expression
            var expression = template[(openBrace + 1)..closeBrace];
            var expanded = ExpandExpression(expression, values);
            result.Append(expanded);
            
            position = closeBrace + 1;
        }
        
        return result.ToString();
    }
    
    private string ExpandExpression(string expression, Dictionary<string, object?> values)
    {
        if (string.IsNullOrEmpty(expression))
        {
            return "";
        }
        
        // Parse operator
        var operatorType = OperatorType.None;
        var startIndex = 0;
        
        if (IsOperator(expression[0]))
        {
            operatorType = GetOperatorType(expression[0]);
            startIndex = 1;
        }
        
        // Parse variable list
        var variableSpec = expression[startIndex..];
        var variables = variableSpec.Split(',', StringSplitOptions.RemoveEmptyEntries);
        
        // Expand based on operator
        return operatorType switch
        {
            OperatorType.None => ExpandSimple(variables, values),
            OperatorType.Reserved => ExpandReserved(variables, values),
            OperatorType.Fragment => ExpandFragment(variables, values),
            OperatorType.Label => ExpandLabel(variables, values),
            OperatorType.PathSegment => ExpandPathSegment(variables, values),
            OperatorType.PathParameter => ExpandPathParameter(variables, values),
            OperatorType.Query => ExpandQuery(variables, values),
            OperatorType.QueryContinuation => ExpandQueryContinuation(variables, values),
            _ => ""
        };
    }
    
    private bool IsOperator(char c)
    {
        return c is '+' or '#' or '.' or '/' or ';' or '?' or '&';
    }
    
    private OperatorType GetOperatorType(char c)
    {
        return c switch
        {
            '+' => OperatorType.Reserved,
            '#' => OperatorType.Fragment,
            '.' => OperatorType.Label,
            '/' => OperatorType.PathSegment,
            ';' => OperatorType.PathParameter,
            '?' => OperatorType.Query,
            '&' => OperatorType.QueryContinuation,
            _ => OperatorType.None
        };
    }
    
    private string ExpandSimple(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, explode, maxLength) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                var stringValue = EncodeValue(value.ToString()!, false);
                
                if (maxLength.HasValue && stringValue.Length > maxLength.Value)
                {
                    stringValue = stringValue[..maxLength.Value];
                }
                
                parts.Add(stringValue);
            }
        }
        
        return string.Join(",", parts);
    }
    
    private string ExpandReserved(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, _, maxLength) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                var stringValue = value.ToString()!;
                
                if (maxLength.HasValue && stringValue.Length > maxLength.Value)
                {
                    stringValue = stringValue[..maxLength.Value];
                }
                
                parts.Add(stringValue);
            }
        }
        
        return string.Join(",", parts);
    }
    
    private string ExpandFragment(string[] variables, Dictionary<string, object?> values)
    {
        var expanded = ExpandReserved(variables, values);
        return string.IsNullOrEmpty(expanded) ? "" : "#" + expanded;
    }
    
    private string ExpandLabel(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, _, _) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                parts.Add(EncodeValue(value.ToString()!, false));
            }
        }
        
        return parts.Count > 0 ? "." + string.Join(".", parts) : "";
    }
    
    private string ExpandPathSegment(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, _, _) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                parts.Add(EncodeValue(value.ToString()!, false));
            }
        }
        
        return parts.Count > 0 ? "/" + string.Join("/", parts) : "";
    }
    
    private string ExpandPathParameter(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, _, _) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                parts.Add($"{name}={EncodeValue(value.ToString()!, false)}");
            }
        }
        
        return parts.Count > 0 ? ";" + string.Join(";", parts) : "";
    }
    
    private string ExpandQuery(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, explode, _) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                var encodedValue = EncodeValue(value.ToString()!, false);
                parts.Add($"{name}={encodedValue}");
            }
        }
        
        return parts.Count > 0 ? "?" + string.Join("&", parts) : "";
    }
    
    private string ExpandQueryContinuation(string[] variables, Dictionary<string, object?> values)
    {
        var parts = new List<string>();
        
        foreach (var variable in variables)
        {
            var (name, _, _) = ParseVariable(variable);
            
            if (values.TryGetValue(name, out var value) && value != null)
            {
                var encodedValue = EncodeValue(value.ToString()!, false);
                parts.Add($"{name}={encodedValue}");
            }
        }
        
        return parts.Count > 0 ? "&" + string.Join("&", parts) : "";
    }
    
    private (string name, bool explode, int? maxLength) ParseVariable(string variable)
    {
        var name = variable.Trim();
        var explode = false;
        int? maxLength = null;
        
        // Check for explode modifier (*)
        if (name.EndsWith('*'))
        {
            explode = true;
            name = name[..^1];
        }
        
        // Check for max length modifier (:n)
        var colonIndex = name.IndexOf(':');
        if (colonIndex >= 0)
        {
            if (int.TryParse(name[(colonIndex + 1)..], out var length))
            {
                maxLength = length;
            }
            name = name[..colonIndex];
        }
        
        return (name, explode, maxLength);
    }
    
    private string EncodeValue(string value, bool allowReserved)
    {
        if (allowReserved)
        {
            return value;
        }
        
        return Uri.EscapeDataString(value);
    }
}
