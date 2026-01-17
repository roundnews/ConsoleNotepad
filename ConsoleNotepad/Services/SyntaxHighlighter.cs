using ConsoleNotepad.Models;

namespace ConsoleNotepad.Services;

public class SyntaxHighlighter
{
    private SyntaxDefinition? _definition;
    
    public void SetDefinition(SyntaxDefinition? definition)
    {
        _definition = definition;
    }
    
    public void RenderLine(string line, int lineNumber, int viewOffsetCol, int maxWidth)
    {
        Console.Write($"{lineNumber + 1,4} | ");
        
        if (_definition == null)
        {
            var visiblePart = GetVisiblePart(line, viewOffsetCol, maxWidth);
            Console.Write(visiblePart);
            return;
        }
        
        var visibleLine = GetVisiblePart(line, viewOffsetCol, maxWidth);
        RenderWithHighlighting(visibleLine);
    }
    
    private string GetVisiblePart(string line, int offset, int maxWidth)
    {
        if (offset >= line.Length)
            return string.Empty;
            
        var length = Math.Min(maxWidth, line.Length - offset);
        return line.Substring(offset, length);
    }
    
    private void RenderWithHighlighting(string line)
    {
        if (_definition == null)
        {
            Console.Write(line);
            return;
        }
        
        int i = 0;
        bool inMultiLineComment = false;
        
        while (i < line.Length)
        {
            if (!inMultiLineComment && !string.IsNullOrEmpty(_definition.MultiLineCommentStart) && 
                line.Substring(i).StartsWith(_definition.MultiLineCommentStart))
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                int endIndex = line.IndexOf(_definition.MultiLineCommentEnd, i + _definition.MultiLineCommentStart.Length);
                if (endIndex != -1)
                {
                    Console.Write(line.Substring(i, endIndex - i + _definition.MultiLineCommentEnd.Length));
                    i = endIndex + _definition.MultiLineCommentEnd.Length;
                }
                else
                {
                    Console.Write(line.Substring(i));
                    i = line.Length;
                }
                Console.ResetColor();
                continue;
            }
            
            if (!string.IsNullOrEmpty(_definition.SingleLineComment) && 
                line.Substring(i).StartsWith(_definition.SingleLineComment))
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write(line.Substring(i));
                Console.ResetColor();
                break;
            }
            
            if (line[i] == _definition.StringDelimiter[0])
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(line[i]);
                i++;
                while (i < line.Length)
                {
                    Console.Write(line[i]);
                    if (line[i] == _definition.StringDelimiter[0] && (i == 0 || line[i - 1] != '\\'))
                    {
                        i++;
                        break;
                    }
                    i++;
                }
                Console.ResetColor();
                continue;
            }
            
            if (!string.IsNullOrEmpty(_definition.CharDelimiter) && line[i] == _definition.CharDelimiter[0])
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(line[i]);
                i++;
                while (i < line.Length)
                {
                    Console.Write(line[i]);
                    if (line[i] == _definition.CharDelimiter[0] && line[i - 1] != '\\')
                    {
                        i++;
                        break;
                    }
                    i++;
                }
                Console.ResetColor();
                continue;
            }
            
            if (char.IsLetter(line[i]) || line[i] == '_' || line[i] == '#')
            {
                var word = ExtractWord(line, ref i);
                
                if (_definition.Preprocessor.Contains(word))
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.Write(word);
                    Console.ResetColor();
                }
                else if (_definition.Keywords.Contains(word))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(word);
                    Console.ResetColor();
                }
                else if (_definition.Types.Contains(word))
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(word);
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(word);
                }
                continue;
            }
            
            if (char.IsDigit(line[i]))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                while (i < line.Length && (char.IsDigit(line[i]) || line[i] == '.' || line[i] == 'x' || line[i] == 'X' || 
                       (line[i] >= 'a' && line[i] <= 'f') || (line[i] >= 'A' && line[i] <= 'F')))
                {
                    Console.Write(line[i]);
                    i++;
                }
                Console.ResetColor();
                continue;
            }
            
            Console.Write(line[i]);
            i++;
        }
    }
    
    private string ExtractWord(string line, ref int index)
    {
        int start = index;
        
        if (line[index] == '#')
        {
            index++;
            while (index < line.Length && char.IsLetter(line[index]))
                index++;
            return line.Substring(start, index - start);
        }
        
        while (index < line.Length && (char.IsLetterOrDigit(line[index]) || line[index] == '_'))
            index++;
            
        return line.Substring(start, index - start);
    }
}
