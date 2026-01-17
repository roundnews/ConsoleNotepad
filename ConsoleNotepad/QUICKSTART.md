# Quick Start Guide

## Running the Console Notepad

1. **Build the project:**
   ```bash
   dotnet build
   dotnet run
   ```

2. **First Time Launch:**
   - The application will create two folders:
     - `SyntaxDefinitions/` - Contains C/C++ syntax by default
     - `BuildConfigurations/` - Contains C/C++ build configs
   - Press F1 to see the help screen

3. **Try the Sample Files:**
   - Press F3 to open a file
   - Navigate to `Examples/sample.cpp` or `Examples/sample.c`
   - See syntax highlighting in action
   - Press F7 to build and run (requires C++ compiler)

## Quick Test Workflow

### Test 1: Create a Simple C++ File
```
1. Press F4 (New File)
2. Type this code:
   #include <iostream>
   int main() {
       std::cout << "Hello!" << std::endl;
       return 0;
   }
3. Press F2 (Save) and enter: test.cpp
4. Press F7 (Build & Run)
```

### Test 2: Try Syntax Highlighting
```
1. Open any .c or .cpp file (F3)
2. Notice:
   - Keywords (if, for, return) in Cyan
   - Types (int, char, void) in Blue
   - Strings in Dark Yellow
   - Comments in Dark Green
   - Numbers in Green
   - #include, #define in Magenta
```

### Test 3: Add Python Support
```
1. Close the editor (F10)
2. Go to SyntaxDefinitions folder
3. Create Python.json with content from README.md
4. Go to BuildConfigurations folder
5. Create Python.json with content from README.md
6. Run the editor again
7. Press F8 to see Python in the language list
```

## Keyboard Cheat Sheet

| Key | Action |
|-----|--------|
| F1 | Help |
| F2 | Save |
| F3 | Open |
| F4 | New |
| F5 | Build |
| F6 | Run |
| F7 | Build & Run |
| F8 | Change Language |
| F9 | Change Build Config |
| F10 | Exit |

## Common Issues

**"cl.exe not found" when building:**
- Solution 1: Run from Visual Studio Developer Command Prompt
- Solution 2: Press F9, select "C/C++ (GCC)" if you have MinGW/GCC

**Cursor not visible:**
- This is normal! The cursor position is shown in the status bar
- The actual insertion point blinks at your current position

**Want to build without running:**
- Press F5 to only compile
- Press F6 to only run (after compiling)

## Advanced Usage

### Custom Compiler Flags
Edit `BuildConfigurations/C_C++.json`:
```json
{
  "CompileCommand": "cl.exe /EHsc /W4 /O2 \"{FILE}\" /Fe\"{OUTPUT}\""
}
```

### Multiple Language Support
You can have multiple build configs for the same language:
- `C_C++ (MSVC).json`
- `C_C++ (GCC).json`
- `C_C++ (Clang).json`

Just give them different "Language" names and switch with F9.

## Happy Coding! ??
