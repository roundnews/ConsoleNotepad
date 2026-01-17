# Configuration Guide

## Overview
Console Notepad uses JSON files to define syntax highlighting and build configurations. This makes it easy to add support for new programming languages without modifying the source code.

## Directory Structure

After first run, two folders are created in the application directory:

```
ConsoleNotepad/
??? SyntaxDefinitions/     # Syntax highlighting rules
?   ??? C_C++.json
??? BuildConfigurations/   # Build and run commands
    ??? C_C++.json
    ??? C_C++ (GCC).json
```

## Syntax Definition Format

### Template
```json
{
  "Language": "LanguageName",
  "Keywords": ["keyword1", "keyword2"],
  "Types": ["type1", "type2"],
  "Preprocessor": ["#directive1"],
  "Operators": ["+", "-", "*"],
  "SingleLineComment": "//",
  "MultiLineCommentStart": "/*",
  "MultiLineCommentEnd": "*/",
  "StringDelimiter": "\"",
  "CharDelimiter": "'",
  "FileExtensions": [".ext"]
}
```

### Field Descriptions

| Field | Type | Description | Example |
|-------|------|-------------|---------|
| Language | string | Display name | "Python" |
| Keywords | string[] | Reserved keywords | ["if", "else", "while"] |
| Types | string[] | Built-in types | ["int", "str", "bool"] |
| Preprocessor | string[] | Preprocessor directives | ["#include", "#define"] |
| Operators | string[] | Operators (optional) | ["+", "-", "=="] |
| SingleLineComment | string | Single line comment marker | "#" or "//" |
| MultiLineCommentStart | string | Multi-line comment start | "/*" or "\"\"\"" |
| MultiLineCommentEnd | string | Multi-line comment end | "*/" or "\"\"\"" |
| StringDelimiter | string | String delimiter | "\"" |
| CharDelimiter | string | Character delimiter | "'" |
| FileExtensions | string[] | Associated file extensions | [".py", ".pyw"] |

### Color Mapping
- **Keywords**: Cyan (e.g., if, while, class)
- **Types**: Blue (e.g., int, string, void)
- **Preprocessor**: Magenta (e.g., #include, #define)
- **Strings/Chars**: Dark Yellow
- **Comments**: Dark Green
- **Numbers**: Green

## Build Configuration Format

### Template
```json
{
  "Language": "LanguageName",
  "CompileCommand": "compiler \"{FILE}\" -o \"{OUTPUT}\"",
  "RunCommand": "\"{OUTPUT}\"",
  "OutputExtension": ".exe",
  "FileExtensions": [".ext"]
}
```

### Field Descriptions

| Field | Type | Description | Example |
|-------|------|-------------|---------|
| Language | string | Display name (should match syntax) | "Python" |
| CompileCommand | string | Command to compile (empty if interpreted) | "gcc \"{FILE}\" -o \"{OUTPUT}\"" |
| RunCommand | string | Command to run | "python \"{FILE}\"" |
| OutputExtension | string | Extension for compiled output | ".exe" or "" |
| FileExtensions | string[] | File types this config applies to | [".c", ".cpp"] |

### Placeholders
- **{FILE}**: Full path to the source file being edited
- **{OUTPUT}**: Path to the output executable (source path + OutputExtension)

### Examples

#### Interpreted Language (Python)
```json
{
  "Language": "Python",
  "CompileCommand": "",
  "RunCommand": "python \"{FILE}\"",
  "OutputExtension": "",
  "FileExtensions": [".py"]
}
```

#### Compiled Language (Java)
```json
{
  "Language": "Java",
  "CompileCommand": "javac \"{FILE}\"",
  "RunCommand": "java -cp \"C:\\path\\to\\dir\" ClassName",
  "OutputExtension": ".class",
  "FileExtensions": [".java"]
}
```

#### With Compiler Flags (C++ with optimizations)
```json
{
  "Language": "C++ (Optimized)",
  "CompileCommand": "g++ -O3 -Wall -std=c++17 \"{FILE}\" -o \"{OUTPUT}\"",
  "RunCommand": "\"{OUTPUT}\"",
  "OutputExtension": ".exe",
  "FileExtensions": [".cpp"]
}
```

## Complete Language Examples

### JavaScript (Node.js)

**SyntaxDefinitions/JavaScript.json:**
```json
{
  "Language": "JavaScript",
  "Keywords": [
    "break", "case", "catch", "class", "const", "continue", "debugger",
    "default", "delete", "do", "else", "export", "extends", "finally",
    "for", "function", "if", "import", "in", "instanceof", "let", "new",
    "return", "super", "switch", "this", "throw", "try", "typeof", "var",
    "void", "while", "with", "yield", "async", "await"
  ],
  "Types": [
    "Array", "Boolean", "Date", "Error", "Function", "JSON", "Math",
    "Number", "Object", "RegExp", "String", "Symbol", "undefined", "null"
  ],
  "Preprocessor": [],
  "Operators": ["+", "-", "*", "/", "%", "=", "==", "===", "!=", "!==", "<", ">", "<=", ">=", "&&", "||", "!"],
  "SingleLineComment": "//",
  "MultiLineCommentStart": "/*",
  "MultiLineCommentEnd": "*/",
  "StringDelimiter": "\"",
  "CharDelimiter": "'",
  "FileExtensions": [".js", ".mjs"]
}
```

**BuildConfigurations/JavaScript.json:**
```json
{
  "Language": "JavaScript",
  "CompileCommand": "",
  "RunCommand": "node \"{FILE}\"",
  "OutputExtension": "",
  "FileExtensions": [".js", ".mjs"]
}
```

### C# (.NET)

**SyntaxDefinitions/CSharp.json:**
```json
{
  "Language": "C#",
  "Keywords": [
    "abstract", "as", "base", "bool", "break", "byte", "case", "catch",
    "char", "checked", "class", "const", "continue", "decimal", "default",
    "delegate", "do", "double", "else", "enum", "event", "explicit",
    "extern", "false", "finally", "fixed", "float", "for", "foreach",
    "goto", "if", "implicit", "in", "int", "interface", "internal", "is",
    "lock", "long", "namespace", "new", "null", "object", "operator", "out",
    "override", "params", "private", "protected", "public", "readonly", "ref",
    "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static",
    "string", "struct", "switch", "this", "throw", "true", "try", "typeof",
    "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "var",
    "virtual", "void", "volatile", "while", "async", "await", "var"
  ],
  "Types": [
    "int", "string", "bool", "byte", "char", "decimal", "double", "float",
    "long", "object", "sbyte", "short", "uint", "ulong", "ushort", "void"
  ],
  "Preprocessor": [
    "#if", "#else", "#elif", "#endif", "#define", "#undef", "#warning",
    "#error", "#line", "#region", "#endregion", "#pragma"
  ],
  "Operators": ["+", "-", "*", "/", "%", "=", "==", "!=", "<", ">", "<=", ">=", "&&", "||", "!"],
  "SingleLineComment": "//",
  "MultiLineCommentStart": "/*",
  "MultiLineCommentEnd": "*/",
  "StringDelimiter": "\"",
  "CharDelimiter": "'",
  "FileExtensions": [".cs"]
}
```

**BuildConfigurations/CSharp.json:**
```json
{
  "Language": "C#",
  "CompileCommand": "csc \"{FILE}\"",
  "RunCommand": "\"{OUTPUT}\"",
  "OutputExtension": ".exe",
  "FileExtensions": [".cs"]
}
```

### Rust

**SyntaxDefinitions/Rust.json:**
```json
{
  "Language": "Rust",
  "Keywords": [
    "as", "break", "const", "continue", "crate", "else", "enum", "extern",
    "false", "fn", "for", "if", "impl", "in", "let", "loop", "match", "mod",
    "move", "mut", "pub", "ref", "return", "self", "Self", "static", "struct",
    "super", "trait", "true", "type", "unsafe", "use", "where", "while",
    "async", "await", "dyn"
  ],
  "Types": [
    "bool", "char", "i8", "i16", "i32", "i64", "i128", "isize",
    "u8", "u16", "u32", "u64", "u128", "usize", "f32", "f64",
    "String", "str", "Vec", "Option", "Result"
  ],
  "Preprocessor": [],
  "Operators": ["+", "-", "*", "/", "%", "=", "==", "!=", "<", ">", "<=", ">=", "&&", "||", "!"],
  "SingleLineComment": "//",
  "MultiLineCommentStart": "/*",
  "MultiLineCommentEnd": "*/",
  "StringDelimiter": "\"",
  "CharDelimiter": "'",
  "FileExtensions": [".rs"]
}
```

**BuildConfigurations/Rust.json:**
```json
{
  "Language": "Rust",
  "CompileCommand": "rustc \"{FILE}\" -o \"{OUTPUT}\"",
  "RunCommand": "\"{OUTPUT}\"",
  "OutputExtension": ".exe",
  "FileExtensions": [".rs"]
}
```

## Installation Steps

1. **Create the JSON files** in the respective directories
2. **Restart the application** (or it will auto-load on next start)
3. **Open a file** with the matching extension
4. **Press F8** to manually select the language if needed
5. **Press F9** to select the build configuration if needed

## Testing Your Configuration

1. Create a simple test file with the appropriate extension
2. Open it in Console Notepad (F3)
3. Check if syntax highlighting works
4. Try to build (F5) and run (F6)
5. Check build output for errors

## Troubleshooting

### Syntax highlighting not working
- Check that `FileExtensions` includes the file extension with the dot (e.g., ".py")
- Verify JSON syntax is valid
- Check that `Language` field matches between syntax and build configs
- Press F8 to manually select the language

### Build fails
- Ensure compiler/interpreter is in system PATH
- Test the command manually in a terminal
- Check placeholder substitution ({FILE}, {OUTPUT})
- Verify working directory is correct
- Check for proper quote escaping

### JSON parsing errors
- Use a JSON validator (jsonlint.com)
- Check for trailing commas (not allowed in JSON)
- Ensure all strings are double-quoted
- Verify brackets and braces match

## Tips

- Keep syntax definitions simple initially
- Test with small example files first
- Use existing definitions as templates
- Comments in JSON are not supported - use separate documentation
- Multiple configurations for the same language are allowed
- File extensions are case-insensitive
- Empty arrays are valid (e.g., `"Preprocessor": []`)

## Default Configurations Location

Configurations are stored in:
```
{ApplicationDirectory}/SyntaxDefinitions/
{ApplicationDirectory}/BuildConfigurations/
```

Where `ApplicationDirectory` is where the .exe is located.
