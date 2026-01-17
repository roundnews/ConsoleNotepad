namespace ConsoleNotepad.Models;

public class TextBuffer
{
    private List<string> _lines;
    
    public int CursorRow { get; set; }
    public int CursorCol { get; set; }
    public int ViewOffsetRow { get; set; }
    public int ViewOffsetCol { get; set; }
    public bool Modified { get; set; }
    public string? FilePath { get; set; }
    
    public int LineCount => _lines.Count;
    
    public TextBuffer()
    {
        _lines = new List<string> { string.Empty };
        CursorRow = 0;
        CursorCol = 0;
        ViewOffsetRow = 0;
        ViewOffsetCol = 0;
        Modified = false;
    }
    
    public string GetLine(int index)
    {
        if (index >= 0 && index < _lines.Count)
            return _lines[index];
        return string.Empty;
    }
    
    public List<string> GetLines() => _lines;
    
    public void SetLines(List<string> lines)
    {
        _lines = lines;
        if (_lines.Count == 0)
            _lines.Add(string.Empty);
    }
    
    public void InsertChar(char c)
    {
        var line = _lines[CursorRow];
        _lines[CursorRow] = line.Insert(CursorCol, c.ToString());
        CursorCol++;
        Modified = true;
    }
    
    public void DeleteChar()
    {
        if (CursorCol > 0)
        {
            var line = _lines[CursorRow];
            _lines[CursorRow] = line.Remove(CursorCol - 1, 1);
            CursorCol--;
            Modified = true;
        }
        else if (CursorRow > 0)
        {
            var currentLine = _lines[CursorRow];
            _lines.RemoveAt(CursorRow);
            CursorRow--;
            CursorCol = _lines[CursorRow].Length;
            _lines[CursorRow] += currentLine;
            Modified = true;
        }
    }
    
    public void DeleteCharForward()
    {
        var line = _lines[CursorRow];
        if (CursorCol < line.Length)
        {
            _lines[CursorRow] = line.Remove(CursorCol, 1);
            Modified = true;
        }
        else if (CursorRow < _lines.Count - 1)
        {
            var nextLine = _lines[CursorRow + 1];
            _lines[CursorRow] += nextLine;
            _lines.RemoveAt(CursorRow + 1);
            Modified = true;
        }
    }
    
    public void InsertNewLine()
    {
        var line = _lines[CursorRow];
        var remainder = line.Substring(CursorCol);
        _lines[CursorRow] = line.Substring(0, CursorCol);
        _lines.Insert(CursorRow + 1, remainder);
        CursorRow++;
        CursorCol = 0;
        Modified = true;
    }
    
    public void Clear()
    {
        _lines.Clear();
        _lines.Add(string.Empty);
        CursorRow = 0;
        CursorCol = 0;
        ViewOffsetRow = 0;
        ViewOffsetCol = 0;
        Modified = false;
        FilePath = null;
    }
}
