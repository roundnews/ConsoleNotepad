using ConsoleNotepad.Models;
using ConsoleNotepad.Services;

namespace ConsoleNotepad.UI;

public class Editor
{
    private readonly TextBuffer _buffer;
    private readonly SyntaxHighlighter _highlighter;
    private readonly SyntaxService _syntaxService;
    private readonly BuildService _buildService;
    private SyntaxDefinition? _currentSyntax;
    private BuildConfiguration? _currentBuildConfig;
    private bool _running;
    private string _statusMessage;
    
    private const int STATUS_BAR_HEIGHT = 2;
    private const int MENU_BAR_HEIGHT = 1;
    
    public Editor()
    {
        _buffer = new TextBuffer();
        _highlighter = new SyntaxHighlighter();
        _syntaxService = new SyntaxService();
        _buildService = new BuildService();
        _running = false;
        _statusMessage = "Welcome to Console Notepad! Press F1 for help.";
    }
    
    public void Run()
    {
        _running = true;
        Console.CursorVisible = false;
        
        try
        {
            while (_running)
            {
                Render();
                HandleInput();
            }
        }
        finally
        {
            Console.Clear();
            Console.CursorVisible = true;
            Console.ResetColor();
        }
    }
    
    private void Render()
    {
        Console.SetCursorPosition(0, 0);
        
        RenderMenuBar();
        RenderEditor();
        RenderStatusBar();
        
        int screenRow = _buffer.CursorRow - _buffer.ViewOffsetRow + MENU_BAR_HEIGHT;
        int screenCol = _buffer.CursorCol - _buffer.ViewOffsetCol + 6;
        Console.SetCursorPosition(screenCol, screenRow);
    }
    
    private void RenderMenuBar()
    {
        Console.BackgroundColor = ConsoleColor.DarkGray;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" F1:Help F2:Save F3:Open F4:New F5:Build F6:Run F7:BuildRun F8:Language F9:BuildCfg F10:Exit");
        Console.Write(new string(' ', Console.WindowWidth - 83));
        Console.ResetColor();
    }
    
    private void RenderEditor()
    {
        int editorHeight = Console.WindowHeight - STATUS_BAR_HEIGHT - MENU_BAR_HEIGHT;
        int editorWidth = Console.WindowWidth - 6;
        
        for (int i = 0; i < editorHeight; i++)
        {
            Console.SetCursorPosition(0, i + MENU_BAR_HEIGHT);
            int lineIndex = _buffer.ViewOffsetRow + i;
            
            if (lineIndex < _buffer.LineCount)
            {
                _highlighter.RenderLine(_buffer.GetLine(lineIndex), lineIndex, _buffer.ViewOffsetCol, editorWidth);
            }
            else
            {
                Console.Write("   ~ ");
            }
            
            Console.Write(new string(' ', Math.Max(0, Console.WindowWidth - Console.CursorLeft)));
        }
    }
    
    private void RenderStatusBar()
    {
        int statusY = Console.WindowHeight - STATUS_BAR_HEIGHT;
        Console.SetCursorPosition(0, statusY);
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
        
        var fileName = _buffer.FilePath != null ? Path.GetFileName(_buffer.FilePath) : "[No Name]";
        var modified = _buffer.Modified ? " [Modified]" : "";
        var language = _currentSyntax?.Language ?? "Plain Text";
        var position = $"Ln {_buffer.CursorRow + 1}, Col {_buffer.CursorCol + 1}";
        
        var statusLine = $" {fileName}{modified} | {language} | {position}";
        Console.Write(statusLine);
        Console.Write(new string(' ', Console.WindowWidth - statusLine.Length));
        
        Console.SetCursorPosition(0, statusY + 1);
        Console.Write($" {_statusMessage}");
        Console.Write(new string(' ', Console.WindowWidth - _statusMessage.Length - 1));
        Console.ResetColor();
    }
    
    private void HandleInput()
    {
        var key = Console.ReadKey(true);
        
        switch (key.Key)
        {
            case ConsoleKey.F1:
                ShowHelp();
                break;
            case ConsoleKey.F2:
                SaveFile();
                break;
            case ConsoleKey.F3:
                OpenFile();
                break;
            case ConsoleKey.F4:
                NewFile();
                break;
            case ConsoleKey.F5:
                BuildFile();
                break;
            case ConsoleKey.F6:
                RunFile();
                break;
            case ConsoleKey.F7:
                BuildAndRun();
                break;
            case ConsoleKey.F8:
                SelectLanguage();
                break;
            case ConsoleKey.F9:
                SelectBuildConfig();
                break;
            case ConsoleKey.F10:
                _running = false;
                break;
            case ConsoleKey.UpArrow:
                MoveCursorUp();
                break;
            case ConsoleKey.DownArrow:
                MoveCursorDown();
                break;
            case ConsoleKey.LeftArrow:
                MoveCursorLeft();
                break;
            case ConsoleKey.RightArrow:
                MoveCursorRight();
                break;
            case ConsoleKey.Home:
                _buffer.CursorCol = 0;
                break;
            case ConsoleKey.End:
                _buffer.CursorCol = _buffer.GetLine(_buffer.CursorRow).Length;
                break;
            case ConsoleKey.PageUp:
                PageUp();
                break;
            case ConsoleKey.PageDown:
                PageDown();
                break;
            case ConsoleKey.Backspace:
                _buffer.DeleteChar();
                break;
            case ConsoleKey.Delete:
                _buffer.DeleteCharForward();
                break;
            case ConsoleKey.Enter:
                _buffer.InsertNewLine();
                break;
            case ConsoleKey.Tab:
                for (int i = 0; i < 4; i++)
                    _buffer.InsertChar(' ');
                break;
            default:
                if (!char.IsControl(key.KeyChar))
                {
                    _buffer.InsertChar(key.KeyChar);
                }
                break;
        }
        
        AdjustViewport();
    }
    
    private void MoveCursorUp()
    {
        if (_buffer.CursorRow > 0)
        {
            _buffer.CursorRow--;
            _buffer.CursorCol = Math.Min(_buffer.CursorCol, _buffer.GetLine(_buffer.CursorRow).Length);
        }
    }
    
    private void MoveCursorDown()
    {
        if (_buffer.CursorRow < _buffer.LineCount - 1)
        {
            _buffer.CursorRow++;
            _buffer.CursorCol = Math.Min(_buffer.CursorCol, _buffer.GetLine(_buffer.CursorRow).Length);
        }
    }
    
    private void MoveCursorLeft()
    {
        if (_buffer.CursorCol > 0)
        {
            _buffer.CursorCol--;
        }
        else if (_buffer.CursorRow > 0)
        {
            _buffer.CursorRow--;
            _buffer.CursorCol = _buffer.GetLine(_buffer.CursorRow).Length;
        }
    }
    
    private void MoveCursorRight()
    {
        var currentLine = _buffer.GetLine(_buffer.CursorRow);
        if (_buffer.CursorCol < currentLine.Length)
        {
            _buffer.CursorCol++;
        }
        else if (_buffer.CursorRow < _buffer.LineCount - 1)
        {
            _buffer.CursorRow++;
            _buffer.CursorCol = 0;
        }
    }
    
    private void PageUp()
    {
        int editorHeight = Console.WindowHeight - STATUS_BAR_HEIGHT - MENU_BAR_HEIGHT;
        _buffer.CursorRow = Math.Max(0, _buffer.CursorRow - editorHeight);
        _buffer.CursorCol = Math.Min(_buffer.CursorCol, _buffer.GetLine(_buffer.CursorRow).Length);
    }
    
    private void PageDown()
    {
        int editorHeight = Console.WindowHeight - STATUS_BAR_HEIGHT - MENU_BAR_HEIGHT;
        _buffer.CursorRow = Math.Min(_buffer.LineCount - 1, _buffer.CursorRow + editorHeight);
        _buffer.CursorCol = Math.Min(_buffer.CursorCol, _buffer.GetLine(_buffer.CursorRow).Length);
    }
    
    private void AdjustViewport()
    {
        int editorHeight = Console.WindowHeight - STATUS_BAR_HEIGHT - MENU_BAR_HEIGHT;
        int editorWidth = Console.WindowWidth - 6;
        
        if (_buffer.CursorRow < _buffer.ViewOffsetRow)
            _buffer.ViewOffsetRow = _buffer.CursorRow;
        if (_buffer.CursorRow >= _buffer.ViewOffsetRow + editorHeight)
            _buffer.ViewOffsetRow = _buffer.CursorRow - editorHeight + 1;
            
        if (_buffer.CursorCol < _buffer.ViewOffsetCol)
            _buffer.ViewOffsetCol = _buffer.CursorCol;
        if (_buffer.CursorCol >= _buffer.ViewOffsetCol + editorWidth)
            _buffer.ViewOffsetCol = _buffer.CursorCol - editorWidth + 1;
    }
    
    private void NewFile()
    {
        if (_buffer.Modified)
        {
            _statusMessage = "Unsaved changes! Save first (F2) or force new (press F4 again)";
            Render();
            var key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.F4)
                return;
        }
        
        _buffer.Clear();
        _currentSyntax = null;
        _currentBuildConfig = null;
        _highlighter.SetDefinition(null);
        _statusMessage = "New file created.";
    }
    
    private void OpenFile()
    {
        Console.CursorVisible = true;
        Console.SetCursorPosition(0, Console.WindowHeight - 1);
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("Open file: ");
        
        var path = Console.ReadLine();
        Console.CursorVisible = false;
        
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            _statusMessage = "File not found or invalid path.";
            return;
        }
        
        try
        {
            var lines = File.ReadAllLines(path).ToList();
            _buffer.SetLines(lines);
            _buffer.FilePath = path;
            _buffer.Modified = false;
            _buffer.CursorRow = 0;
            _buffer.CursorCol = 0;
            _buffer.ViewOffsetRow = 0;
            _buffer.ViewOffsetCol = 0;
            
            var extension = Path.GetExtension(path);
            _currentSyntax = _syntaxService.GetDefinitionByExtension(extension);
            _currentBuildConfig = _buildService.GetConfigurationByExtension(extension);
            _highlighter.SetDefinition(_currentSyntax);
            
            _statusMessage = $"Opened: {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            _statusMessage = $"Error opening file: {ex.Message}";
        }
    }
    
    private void SaveFile()
    {
        if (_buffer.FilePath == null)
        {
            Console.CursorVisible = true;
            Console.SetCursorPosition(0, Console.WindowHeight - 1);
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Save as: ");
            
            var path = Console.ReadLine();
            Console.CursorVisible = false;
            
            if (string.IsNullOrWhiteSpace(path))
            {
                _statusMessage = "Save cancelled.";
                return;
            }
            
            _buffer.FilePath = path;
            
            var extension = Path.GetExtension(path);
            _currentSyntax = _syntaxService.GetDefinitionByExtension(extension);
            _currentBuildConfig = _buildService.GetConfigurationByExtension(extension);
            _highlighter.SetDefinition(_currentSyntax);
        }
        
        try
        {
            File.WriteAllLines(_buffer.FilePath, _buffer.GetLines());
            _buffer.Modified = false;
            _statusMessage = $"Saved: {Path.GetFileName(_buffer.FilePath)}";
        }
        catch (Exception ex)
        {
            _statusMessage = $"Error saving file: {ex.Message}";
        }
    }
    
    private async void BuildFile()
    {
        if (_buffer.FilePath == null)
        {
            _statusMessage = "Save the file first before building.";
            return;
        }
        
        if (_currentBuildConfig == null)
        {
            _statusMessage = "No build configuration for this file type. Press F9 to select one.";
            return;
        }
        
        if (_buffer.Modified)
        {
            SaveFile();
        }
        
        _statusMessage = "Building...";
        Render();
        
        var (success, output) = await _buildService.CompileAsync(_buffer.FilePath, _currentBuildConfig);
        
        ShowOutput("Build Output", output, success);
    }
    
    private async void RunFile()
    {
        if (_buffer.FilePath == null)
        {
            _statusMessage = "Save the file first before running.";
            return;
        }
        
        if (_currentBuildConfig == null)
        {
            _statusMessage = "No build configuration for this file type.";
            return;
        }
        
        _statusMessage = "Running...";
        Render();
        
        var (success, output) = await _buildService.RunAsync(_buffer.FilePath, _currentBuildConfig);
        
        ShowOutput("Run Output", output, success);
    }
    
    private async void BuildAndRun()
    {
        if (_buffer.FilePath == null)
        {
            _statusMessage = "Save the file first before building.";
            return;
        }
        
        if (_currentBuildConfig == null)
        {
            _statusMessage = "No build configuration for this file type.";
            return;
        }
        
        if (_buffer.Modified)
        {
            SaveFile();
        }
        
        _statusMessage = "Building...";
        Render();
        
        var (buildSuccess, buildOutput) = await _buildService.CompileAsync(_buffer.FilePath, _currentBuildConfig);
        
        if (!buildSuccess)
        {
            ShowOutput("Build Failed", buildOutput, false);
            return;
        }
        
        _statusMessage = "Running...";
        Render();
        
        var (runSuccess, runOutput) = await _buildService.RunAsync(_buffer.FilePath, _currentBuildConfig);
        
        ShowOutput("Build & Run Output", $"=== BUILD ===\n{buildOutput}\n\n=== RUN ===\n{runOutput}", runSuccess);
    }
    
    private void SelectLanguage()
    {
        var languages = _syntaxService.GetAvailableLanguages();
        Console.Clear();
        Console.WriteLine("Select Language Syntax:");
        Console.WriteLine("0. None (Plain Text)");
        
        for (int i = 0; i < languages.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {languages[i]}");
        }
        
        Console.Write("\nEnter number: ");
        Console.CursorVisible = true;
        var input = Console.ReadLine();
        Console.CursorVisible = false;
        
        if (int.TryParse(input, out int choice))
        {
            if (choice == 0)
            {
                _currentSyntax = null;
                _highlighter.SetDefinition(null);
                _statusMessage = "Syntax highlighting disabled.";
            }
            else if (choice > 0 && choice <= languages.Count)
            {
                _currentSyntax = _syntaxService.GetDefinitionByLanguage(languages[choice - 1]);
                _highlighter.SetDefinition(_currentSyntax);
                _statusMessage = $"Language set to: {languages[choice - 1]}";
            }
        }
        
        Console.Clear();
    }
    
    private void SelectBuildConfig()
    {
        var configs = _buildService.GetAvailableLanguages();
        Console.Clear();
        Console.WriteLine("Select Build Configuration:");
        Console.WriteLine("0. None");
        
        for (int i = 0; i < configs.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {configs[i]}");
        }
        
        Console.Write("\nEnter number: ");
        Console.CursorVisible = true;
        var input = Console.ReadLine();
        Console.CursorVisible = false;
        
        if (int.TryParse(input, out int choice))
        {
            if (choice == 0)
            {
                _currentBuildConfig = null;
                _statusMessage = "Build configuration cleared.";
            }
            else if (choice > 0 && choice <= configs.Count)
            {
                _currentBuildConfig = _buildService.GetConfigurationByLanguage(configs[choice - 1]);
                _statusMessage = $"Build config set to: {configs[choice - 1]}";
            }
        }
        
        Console.Clear();
    }
    
    private void ShowOutput(string title, string output, bool success)
    {
        Console.Clear();
        Console.BackgroundColor = success ? ConsoleColor.DarkGreen : ConsoleColor.DarkRed;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($" {title} ");
        Console.ResetColor();
        Console.WriteLine(new string('=', Console.WindowWidth));
        Console.WriteLine(output);
        Console.WriteLine(new string('=', Console.WindowWidth));
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
        Console.Clear();
        _statusMessage = success ? $"{title} completed successfully." : $"{title} failed.";
    }
    
    private void ShowHelp()
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(" Console Notepad - Help ");
        Console.ResetColor();
        Console.WriteLine(new string('=', Console.WindowWidth));
        Console.WriteLine();
        Console.WriteLine("KEYBOARD SHORTCUTS:");
        Console.WriteLine("  F1  - Show this help");
        Console.WriteLine("  F2  - Save file");
        Console.WriteLine("  F3  - Open file");
        Console.WriteLine("  F4  - New file");
        Console.WriteLine("  F5  - Build/Compile current file");
        Console.WriteLine("  F6  - Run current file");
        Console.WriteLine("  F7  - Build and Run");
        Console.WriteLine("  F8  - Select language/syntax");
        Console.WriteLine("  F9  - Select build configuration");
        Console.WriteLine("  F10 - Exit");
        Console.WriteLine();
        Console.WriteLine("NAVIGATION:");
        Console.WriteLine("  Arrow Keys - Move cursor");
        Console.WriteLine("  Home/End   - Start/End of line");
        Console.WriteLine("  Page Up/Down - Scroll page");
        Console.WriteLine("  Tab        - Insert 4 spaces");
        Console.WriteLine();
        Console.WriteLine("FEATURES:");
        Console.WriteLine("  - Syntax highlighting for C/C++ (extensible)");
        Console.WriteLine("  - Build and run support (configurable)");
        Console.WriteLine("  - Syntax definitions stored in: SyntaxDefinitions/");
        Console.WriteLine("  - Build configs stored in: BuildConfigurations/");
        Console.WriteLine("  - Edit JSON files to add new language support");
        Console.WriteLine();
        Console.WriteLine(new string('=', Console.WindowWidth));
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
        Console.Clear();
    }
}
