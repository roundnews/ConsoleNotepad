# Console Notepad - Advanced Text Editor

A fully-featured console-based text editor with syntax highlighting, build/run capabilities, and extensible language support.

## Features

### Core Features
- **Full Text Editing**: Insert, delete, navigate through text files
- **Syntax Highlighting**: Color-coded syntax for better code readability
- **Build & Run**: Compile and execute code directly from the editor
- **Extensible**: Add support for new languages via JSON configuration files

### Built-in Language Support
- **C/C++**: Complete syntax highlighting and build support
  - Uses Microsoft C++ Developer Tools (cl.exe) by default
  - Alternative GCC configuration included
  - Keywords, types, preprocessor directives highlighted
  - String and comment highlighting

### Keyboard Shortcuts

#### File Operations
- **F1**: Show help
- **F2**: Save file (or Save As if new)
- **F3**: Open file
- **F4**: New file
- **F10**: Exit

#### Build & Run
- **F5**: Build/Compile current file
- **F6**: Run current file
- **F7**: Build and Run (combined)

#### Configuration
- **F8**: Select language/syntax highlighting
- **F9**: Select build configuration

#### Navigation
- **Arrow Keys**: Move cursor
- **Home/End**: Jump to start/end of line
- **Page Up/Down**: Scroll by page
- **Tab**: Insert 4 spaces

## Adding New Language Support

### Syntax Highlighting

1. Navigate to the `SyntaxDefinitions` folder (created on first run)
2. Create a new JSON file (e.g., `Python.json`)
3. Define the syntax rules:

```json
{
  "Language": "Python",
  "Keywords": ["if", "else", "elif", "for", "while", "def", "class", "import", "from", "return", "try", "except", "finally", "with", "as", "pass", "break", "continue"],
  "Types": ["int", "str", "float", "bool", "list", "dict", "tuple", "set"],
  "Preprocessor": [],
  "Operators": ["+", "-", "*", "/", "=", "==", "!=", "<", ">", "<=", ">="],
  "SingleLineComment": "#",
  "MultiLineCommentStart": "\"\"\"",
  "MultiLineCommentEnd": "\"\"\"",
  "StringDelimiter": "\"",
  "CharDelimiter": "'",
  "FileExtensions": [".py"]
}
```

### Build Configuration

1. Navigate to the `BuildConfigurations` folder (created on first run)
2. Create a new JSON file (e.g., `Python.json`)
3. Define the build rules:

```json
{
  "Language": "Python",
  "CompileCommand": "",
  "RunCommand": "python \"{FILE}\"",
  "OutputExtension": "",
  "FileExtensions": [".py"]
}
```

**Placeholders:**
- `{FILE}`: Full path to the source file
- `{OUTPUT}`: Path to the output executable

### Example: Java Support

**SyntaxDefinitions/Java.json:**
```json
{
  "Language": "Java",
  "Keywords": ["public", "private", "protected", "class", "interface", "extends", "implements", "if", "else", "while", "for", "return", "new", "static", "final", "void", "this", "super", "try", "catch", "finally", "throw", "throws"],
  "Types": ["int", "long", "short", "byte", "float", "double", "boolean", "char", "String"],
  "Preprocessor": ["package", "import"],
  "Operators": ["+", "-", "*", "/", "=", "==", "!=", "<", ">", "<=", ">="],
  "SingleLineComment": "//",
  "MultiLineCommentStart": "/*",
  "MultiLineCommentEnd": "*/",
  "StringDelimiter": "\"",
  "CharDelimiter": "'",
  "FileExtensions": [".java"]
}
```

**BuildConfigurations/Java.json:**
```json
{
  "Language": "Java",
  "CompileCommand": "javac \"{FILE}\"",
  "RunCommand": "java -cp \"{OUTPUT}\" Main",
  "OutputExtension": ".class",
  "FileExtensions": [".java"]
}
```

## Usage Examples

### Opening an Existing File
1. Press **F3**
2. Enter the full path to the file
3. The editor will auto-detect syntax based on file extension

### Creating and Building a C++ Program
1. Press **F4** to create a new file
2. Write your C++ code
3. Press **F2** to save (enter filename with .cpp extension)
4. Press **F7** to build and run

### Switching Languages
1. Open a file or create new
2. Press **F8**
3. Select the desired language from the list
4. Syntax highlighting will update immediately

## Build System Requirements

### For C/C++
- **Windows (MSVC)**: Install Visual Studio with C++ development tools
  - Ensure `cl.exe` is in PATH or run from Developer Command Prompt
- **Windows/Linux (GCC)**: Install MinGW or GCC
  - Use F9 to switch to "C/C++ (GCC)" configuration

### For Other Languages
- Ensure the compiler/interpreter is installed and available in PATH
- Configure the build commands in JSON files as shown above

## Technical Details

### Architecture
- **Models**: Data structures (TextBuffer, SyntaxDefinition, BuildConfiguration)
- **Services**: Core logic (SyntaxService, BuildService, SyntaxHighlighter)
- **UI**: User interface (Editor)

### File Storage
- **SyntaxDefinitions/**: JSON files defining syntax highlighting rules
- **BuildConfigurations/**: JSON files defining build/run commands
- Both directories are created automatically in the application directory

### Color Scheme
- **Keywords**: Cyan
- **Types**: Blue
- **Preprocessor**: Magenta
- **Strings/Chars**: Dark Yellow
- **Comments**: Dark Green
- **Numbers**: Green

## Tips
- Files are auto-saved before building
- Use Ctrl+C to interrupt long-running programs (in output view)
- Modifications are tracked and shown in status bar
- Current line and column position always visible
- Viewport automatically adjusts for long lines

## Troubleshooting

**Build fails with "cl.exe not found":**
- Run the editor from Visual Studio Developer Command Prompt, or
- Press F9 and switch to "C/C++ (GCC)" configuration if you have GCC installed

**Syntax highlighting not working:**
- Press F8 to manually select the language
- Ensure the file extension matches the SyntaxDefinition

**Can't see cursor:**
- Cursor position shown in status bar (bottom)
- Actual cursor appears at the current editing position

## License
Free to use and modify.
