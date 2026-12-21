namespace CalculatorApp;

public static class Calculator
{
    public static int Add(int firstNumber, int secondNumber) => firstNumber + secondNumber;

    public static int Subtract(int firstNumber, int secondNumber) => firstNumber - secondNumber;

    public static int Product(int firstNumber, int secondNumber) => firstNumber * secondNumber;
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Simple Calculator");
        Console.WriteLine($"2 + 3 = {Calculator.Add(2, 3)}");
        Console.WriteLine($"8 - 5 = {Calculator.Subtract(8, 5)}");
        Console.WriteLine($"4 * 6 = {Calculator.Product(4, 6)}");
    }
}
