using System;

public static class SimpleCalculator
{
    public static string Calculate(int operand1, int operand2, string operation)
    {
        if (operation == "/")
        {
            try
            {
                return $"{operand1} / {operand2} = {operand1 / operand2}";
            }
            catch (DivideByZeroException)
            {
                return "Division by zero is not allowed.";
            }
        }

        switch (operation)
        {
            case "+":
                return $"{operand1} + {operand2} = {operand1 + operand2}";

            case "*":
                return $"{operand1} * {operand2} = {operand1 * operand2}";

            case null:
                throw new ArgumentNullException();
            
            case "":
                throw new ArgumentException();

            default:
                throw new ArgumentOutOfRangeException();
        }
        
    }
}
