#include <iostream>
using namespace std;

// Sample C++ program to test the editor
int main() {
    int number = 42;
    float pi = 3.14159;
    char letter = 'A';
    string message = "Hello, Console Notepad!";
    
    cout << "Testing syntax highlighting:" << endl;
    cout << "Number: " << number << endl;
    cout << "Pi: " << pi << endl;
    cout << "Letter: " << letter << endl;
    cout << message << endl;
    
    /* Multi-line comment
       for testing
       syntax highlighting */
    
    for (int i = 0; i < 5; i++) {
        cout << "Loop iteration: " << i << endl;
    }
    
    return 0;
}
