# Sample Python program for testing
# Copy Python_SyntaxDefinition.json to SyntaxDefinitions/Python.json
# Copy Python_BuildConfiguration.json to BuildConfigurations/Python.json

def fibonacci(n):
    """Calculate fibonacci number"""
    if n <= 1:
        return n
    return fibonacci(n-1) + fibonacci(n-2)

def main():
    print("Python Syntax Highlighting Test")
    
    # Test variables
    number = 42
    pi = 3.14159
    message = "Hello from Python!"
    is_valid = True
    
    print(f"Number: {number}")
    print(f"Pi: {pi}")
    print(f"Message: {message}")
    print(f"Valid: {is_valid}")
    
    # Test loop
    for i in range(5):
        print(f"Fibonacci({i}) = {fibonacci(i)}")
    
    # Test list comprehension
    squares = [x**2 for x in range(10)]
    print(f"Squares: {squares}")

if __name__ == "__main__":
    main()
