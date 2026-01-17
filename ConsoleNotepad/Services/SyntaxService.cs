using System.Text.Json;
using ConsoleNotepad.Models;

namespace ConsoleNotepad.Services;

public class SyntaxService
{
    private readonly Dictionary<string, SyntaxDefinition> _syntaxDefinitions;
    private readonly string _definitionsPath;
    
    public SyntaxService()
    {
        _syntaxDefinitions = new Dictionary<string, SyntaxDefinition>();
        _definitionsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SyntaxDefinitions");
        Directory.CreateDirectory(_definitionsPath);
        
        LoadDefaultDefinitions();
        LoadCustomDefinitions();
    }
    
    private void LoadDefaultDefinitions()
    {
        var cppDefinition = new SyntaxDefinition
        {
            Language = "C/C++",
            Keywords = new[]
            {
                "if", "else", "while", "for", "do", "switch", "case", "default", "break",
                "continue", "return", "goto", "sizeof", "typedef", "struct", "union", "enum",
                "const", "static", "extern", "auto", "register", "volatile", "inline",
                "class", "public", "private", "protected", "virtual", "namespace", "using",
                "try", "catch", "throw", "template", "typename", "new", "delete", "this",
                "operator", "friend", "explicit", "mutable", "nullptr", "constexpr",
                "static_assert", "decltype", "auto"
            },
            Types = new[]
            {
                "void", "int", "char", "short", "long", "float", "double", "signed",
                "unsigned", "bool", "size_t", "wchar_t", "int8_t", "int16_t", "int32_t",
                "int64_t", "uint8_t", "uint16_t", "uint32_t", "uint64_t", "string"
            },
            Preprocessor = new[]
            {
                "#include", "#define", "#undef", "#ifdef", "#ifndef", "#if", "#else",
                "#elif", "#endif", "#error", "#pragma", "#warning"
            },
            Operators = new[] { "+", "-", "*", "/", "%", "=", "==", "!=", "<", ">", "<=", ">=", "&&", "||", "!", "&", "|", "^", "~", "<<", ">>" },
            SingleLineComment = "//",
            MultiLineCommentStart = "/*",
            MultiLineCommentEnd = "*/",
            StringDelimiter = "\"",
            CharDelimiter = "'",
            FileExtensions = new[] { ".c", ".cpp", ".h", ".hpp", ".cc", ".cxx" }
        };
        
        _syntaxDefinitions["C/C++"] = cppDefinition;
        SaveDefinition(cppDefinition);
    }
    
    private void LoadCustomDefinitions()
    {
        if (!Directory.Exists(_definitionsPath))
            return;
            
        foreach (var file in Directory.GetFiles(_definitionsPath, "*.json"))
        {
            try
            {
                var json = File.ReadAllText(file);
                var definition = JsonSerializer.Deserialize<SyntaxDefinition>(json);
                if (definition != null && !string.IsNullOrEmpty(definition.Language))
                {
                    _syntaxDefinitions[definition.Language] = definition;
                }
            }
            catch
            {
            }
        }
    }
    
    public void SaveDefinition(SyntaxDefinition definition)
    {
        var safeFileName = SanitizeFileName(definition.Language);
        var fileName = Path.Combine(_definitionsPath, $"{safeFileName}.json");
        var json = JsonSerializer.Serialize(definition, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fileName, json);
    }
    
    private string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        return sanitized;
    }
    
    public SyntaxDefinition? GetDefinitionByExtension(string extension)
    {
        return _syntaxDefinitions.Values.FirstOrDefault(d => 
            d.FileExtensions.Any(ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase)));
    }
    
    public SyntaxDefinition? GetDefinitionByLanguage(string language)
    {
        _syntaxDefinitions.TryGetValue(language, out var definition);
        return definition;
    }
    
    public List<string> GetAvailableLanguages()
    {
        return _syntaxDefinitions.Keys.ToList();
    }
}
