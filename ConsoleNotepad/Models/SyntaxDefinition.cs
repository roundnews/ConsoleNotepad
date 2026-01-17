namespace ConsoleNotepad.Models;

public class SyntaxDefinition
{
    public string Language { get; set; } = string.Empty;
    public string[] Keywords { get; set; } = Array.Empty<string>();
    public string[] Types { get; set; } = Array.Empty<string>();
    public string[] Preprocessor { get; set; } = Array.Empty<string>();
    public string[] Operators { get; set; } = Array.Empty<string>();
    public string SingleLineComment { get; set; } = string.Empty;
    public string MultiLineCommentStart { get; set; } = string.Empty;
    public string MultiLineCommentEnd { get; set; } = string.Empty;
    public string StringDelimiter { get; set; } = "\"";
    public string CharDelimiter { get; set; } = "'";
    public string[] FileExtensions { get; set; } = Array.Empty<string>();
}
