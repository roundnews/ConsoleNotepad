# ?? Launch Instructions

## How to Run Console Notepad

### Method 1: Using .NET CLI (Recommended)

```bash
# Navigate to project directory
cd ConsoleNotepad

# Run the application
dotnet run
```

### Method 2: Build and Run Separately

```bash
# Build the project
dotnet build

# Run the executable
cd bin\Debug\net8.0
ConsoleNotepad.exe
```

### Method 3: From Visual Studio

1. Open the solution in Visual Studio
2. Press **F5** (Run) or **Ctrl+F5** (Run without debugging)

---

## First Launch

When you first run the application:

1. **Two directories will be created automatically:**
   - `bin/Debug/net8.0/SyntaxDefinitions/`
   - `bin/Debug/net8.0/BuildConfigurations/`

2. **Default configurations will be generated:**
   - C/C++ syntax highlighting (C_C++.json)
   - C/C++ MSVC build config (C_C++.json)
   - C/C++ GCC build config (C_C++ (GCC).json)

3. **You'll see the main editor screen** with:
   - Menu bar at the top
   - Empty editor in the middle
   - Status bar at the bottom

---

## Quick Test After Launch

### Test 1: Basic Editing (30 seconds)

1. **Press F4** to create a new file
2. **Type some text**
3. **Use arrow keys** to navigate
4. **Press F1** to see help

? If you can type and navigate, the editor works!

### Test 2: Syntax Highlighting (1 minute)

1. **Press F4** to create a new file
2. **Type this C++ code:**
   ```cpp
   #include <iostream>
   int main() {
       std::cout << "Hello!" << std::endl;
       return 0;
   }
   ```
3. **Watch the colors appear:**
   - `#include` should be **magenta**
   - `int` should be **blue**
   - `return` should be **cyan**
   - `"Hello!"` should be **dark yellow**
   - `0` should be **green**

? If you see colors, syntax highlighting works!

### Test 3: File Operations (1 minute)

1. **Press F2** to save
2. **Type:** `test.cpp` and press Enter
3. **Press F3** to open
4. **Type:** `test.cpp` and press Enter
5. **The file should load** with your code

? If the file saved and loaded, file operations work!

### Test 4: Build & Run (2 minutes) - OPTIONAL

**Requirements:** Visual Studio C++ tools or MinGW/GCC installed

1. **Open the sample file:**
   - Press **F3**
   - Type: `Examples/sample.cpp`
   - Press Enter

2. **Build and run:**
   - Press **F7** (Build & Run)
   - Wait for compilation
   - See the output

? If you see "Hello, Console Notepad!" in the output, build system works!

**Note:** If F7 fails with "cl.exe not found":
- Either run from Visual Studio Developer Command Prompt
- Or press **F9**, select "C/C++ (GCC)" if you have GCC

---

## Keyboard Quick Reference

**For your first session, remember these 5 keys:**

| Key | What It Does |
|-----|--------------|
| **F1** | Help (press this if stuck!) |
| **F4** | New file |
| **F2** | Save file |
| **F3** | Open file |
| **F10** | Exit |

Everything else can be learned from the F1 help screen!

---

## Common First-Time Issues

### "Build failed: cl.exe not found"
**Solution 1:** Run from Developer Command Prompt for Visual Studio
**Solution 2:** Press F9 and select "C/C++ (GCC)" if you have GCC
**Solution 3:** Just skip build testing for now - editing works fine!

### "Colors look weird"
**Cause:** Your terminal color scheme affects the display
**Solution:** Try Windows Terminal for best colors
**Alternative:** Colors still work, they just adapt to your theme

### "Can't see the cursor"
**This is normal!** The cursor position shows in the status bar (bottom)
The actual cursor is a blinking block at your edit position

### "How do I exit?"
Press **F10**

### "I pressed something and now I'm confused"
Press **F10** to exit and restart, or press **F1** for help

---

## What to Try Next

After you've tested basic functionality:

1. **Read the README.md** for full features
2. **Try the QUICKSTART.md** for common workflows
3. **Add Python support** (see CONFIGURATION.md)
4. **Explore the Examples/** folder
5. **Create your own syntax definitions**

---

## System Requirements

? **Required:**
- .NET 8.0 Runtime (or SDK)
- Windows/Linux/macOS console
- Keyboard

? **Optional (for C/C++ building):**
- Visual Studio with C++ tools (MSVC), OR
- MinGW-w64 or GCC

? **Recommended:**
- Windows Terminal (for best colors)
- Console window of at least 80x24 characters

---

## Getting Help

### Built-in Help
- **Press F1** anytime in the editor

### Documentation
- **README.md** - Complete documentation
- **QUICKSTART.md** - Common tasks
- **CONFIGURATION.md** - Adding languages
- **FEATURES.md** - Technical details
- **VISUAL_GUIDE.md** - UI explanation

### Quick Answers

**Q: How do I type code?**
A: Just start typing! Use F4 for new file.

**Q: How do I save?**
A: Press F2, then type the filename.

**Q: How do I change language highlighting?**
A: Press F8 and select from the list.

**Q: Can I use this for Python/Java/etc?**
A: Yes! See CONFIGURATION.md to add support.

**Q: Is this like Notepad++?**
A: Similar! But in the console with keyboard shortcuts.

---

## Success Checklist

After first launch, you should be able to:

- [ ] See the editor interface
- [ ] Type text
- [ ] Move cursor with arrow keys
- [ ] Create new file (F4)
- [ ] Save file (F2)
- [ ] Open file (F3)
- [ ] See syntax highlighting for C/C++
- [ ] View help screen (F1)
- [ ] Exit cleanly (F10)

**If all boxes are checked: You're ready to code! ??**

---

## Next Steps

1. **Try editing a real file** from Examples/
2. **Customize with your own syntax definitions**
3. **Set up build configs** for your favorite languages
4. **Read the full documentation** to discover all features

---

**Remember:** Press F1 anytime for help!

**Have fun coding in your new console editor!** ??

---

## Quick Command Reference

```bash
# Build and run in one command
dotnet run --project ConsoleNotepad

# Build only
dotnet build ConsoleNotepad

# Run the built executable
.\ConsoleNotepad\bin\Debug\net8.0\ConsoleNotepad.exe

# Build in Release mode (faster)
dotnet build -c Release ConsoleNotepad
.\ConsoleNotepad\bin\Release\net8.0\ConsoleNotepad.exe
```

---

**Ready? Let's go!**

```bash
dotnet run
```

?? **Happy editing!**
