namespace ConsoleNotepad.Models;

public class BuildConfiguration
{
    public string Language { get; set; } = string.Empty;
    public string CompileCommand { get; set; } = string.Empty;
    public string RunCommand { get; set; } = string.Empty;
    public string OutputExtension { get; set; } = string.Empty;
    public string[] FileExtensions { get; set; } = Array.Empty<string>();
}
