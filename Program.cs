using ConsoleNotepad.UI;

Console.Title = "Console Notepad - Advanced Text Editor";

try
{
    var editor = new Editor();
    editor.Run();
}
catch (Exception ex)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Fatal Error:");
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.StackTrace);
    Console.ResetColor();
    Console.WriteLine("\nPress any key to exit...");
    Console.ReadKey();
}
