using System.Text.Json;
using ConsoleNotepad.Models;

namespace ConsoleNotepad.Services;

public class BuildService
{
    private readonly Dictionary<string, BuildConfiguration> _buildConfigurations;
    private readonly string _configurationsPath;
    
    public BuildService()
    {
        _buildConfigurations = new Dictionary<string, BuildConfiguration>();
        _configurationsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BuildConfigurations");
        Directory.CreateDirectory(_configurationsPath);
        
        LoadDefaultConfigurations();
        LoadCustomConfigurations();
    }
    
    private void LoadDefaultConfigurations()
    {
        var cppConfig = new BuildConfiguration
        {
            Language = "C/C++",
            CompileCommand = "cl.exe /EHsc \"{FILE}\" /Fe\"{OUTPUT}\"",
            RunCommand = "\"{OUTPUT}\"",
            OutputExtension = ".exe",
            FileExtensions = new[] { ".c", ".cpp", ".cc", ".cxx" }
        };
        
        _buildConfigurations["C/C++"] = cppConfig;
        SaveConfiguration(cppConfig);
        
        var cppGccConfig = new BuildConfiguration
        {
            Language = "C/C++ (GCC)",
            CompileCommand = "gcc \"{FILE}\" -o \"{OUTPUT}\"",
            RunCommand = "\"{OUTPUT}\"",
            OutputExtension = ".exe",
            FileExtensions = new[] { ".c", ".cpp", ".cc", ".cxx" }
        };
        
        _buildConfigurations["C/C++ (GCC)"] = cppGccConfig;
        SaveConfiguration(cppGccConfig);
    }
    
    private void LoadCustomConfigurations()
    {
        if (!Directory.Exists(_configurationsPath))
            return;
            
        foreach (var file in Directory.GetFiles(_configurationsPath, "*.json"))
        {
            try
            {
                var json = File.ReadAllText(file);
                var config = JsonSerializer.Deserialize<BuildConfiguration>(json);
                if (config != null && !string.IsNullOrEmpty(config.Language))
                {
                    _buildConfigurations[config.Language] = config;
                }
            }
            catch
            {
            }
        }
    }
    
    public void SaveConfiguration(BuildConfiguration config)
    {
        var safeFileName = SanitizeFileName(config.Language);
        var fileName = Path.Combine(_configurationsPath, $"{safeFileName}.json");
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fileName, json);
    }
    
    private string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        return sanitized;
    }
    
    public BuildConfiguration? GetConfigurationByExtension(string extension)
    {
        return _buildConfigurations.Values.FirstOrDefault(c => 
            c.FileExtensions.Any(ext => ext.Equals(extension, StringComparison.OrdinalIgnoreCase)));
    }
    
    public BuildConfiguration? GetConfigurationByLanguage(string language)
    {
        _buildConfigurations.TryGetValue(language, out var config);
        return config;
    }
    
    public List<string> GetAvailableLanguages()
    {
        return _buildConfigurations.Keys.ToList();
    }
    
    public async Task<(bool success, string output)> CompileAsync(string filePath, BuildConfiguration config)
    {
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
        var outputPath = Path.Combine(Path.GetDirectoryName(filePath) ?? ".", fileNameWithoutExt + config.OutputExtension);
        
        var command = config.CompileCommand
            .Replace("{FILE}", filePath)
            .Replace("{OUTPUT}", outputPath);
            
        var result = await ExecuteCommandAsync(command, Path.GetDirectoryName(filePath) ?? ".");
        return (result.exitCode == 0, result.output);
    }
    
    public async Task<(bool success, string output)> RunAsync(string filePath, BuildConfiguration config)
    {
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
        var outputPath = Path.Combine(Path.GetDirectoryName(filePath) ?? ".", fileNameWithoutExt + config.OutputExtension);
        
        if (!File.Exists(outputPath))
        {
            return (false, "Executable not found. Please compile first.");
        }
        
        var command = config.RunCommand.Replace("{OUTPUT}", outputPath);
        var result = await ExecuteCommandAsync(command, Path.GetDirectoryName(filePath) ?? ".");
        return (true, result.output);
    }
    
    private async Task<(int exitCode, string output)> ExecuteCommandAsync(string command, string workingDirectory)
    {
        var processInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c {command}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = workingDirectory
        };
        
        using var process = System.Diagnostics.Process.Start(processInfo);
        if (process == null)
            return (-1, "Failed to start process");
            
        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        
        var combinedOutput = output;
        if (!string.IsNullOrEmpty(error))
        {
            combinedOutput += "\n--- ERRORS ---\n" + error;
        }
        
        return (process.ExitCode, combinedOutput);
    }
}
