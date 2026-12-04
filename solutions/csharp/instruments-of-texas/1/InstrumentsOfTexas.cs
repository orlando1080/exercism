using System;

public class CalculationException : Exception
{
    
    public CalculationException(int operand1, int operand2, string message, Exception inner) : base(message, inner)
    // TODO: complete the definition of the constructor
    {
        Operand1 = operand1;
        Operand2 = operand2;
    }

    public int Operand1 { get; set; }
    public int Operand2 { get; set; }
}

public class CalculatorTestHarness
{
    private Calculator calculator;

    public CalculatorTestHarness(Calculator calculator)
    {
        this.calculator = calculator;
    }

    public string TestMultiplication(int x, int y)
    {
        try
        {
            this.Multiply(x, y);
            return "Multiply succeeded";
        } catch (CalculationException ex) when (x < 0 && y < 0)
        {
            return "Multiply failed for negative operands. Arithmetic operation resulted in an overflow.";
        } catch (CalculationException ex) when (x > 0 && y > 0)
        {
            return $"Multiply failed for mixed or positive operands. {ex.Message}";
        }
    }

    public void Multiply(int x, int y)
    {
        try 
        {
            this.calculator.Multiply(x, y);
        }
        
        catch (OverflowException ex)
        {
            throw new CalculationException(x, y, ex.Message, ex);
        }
    }
}


// Please do not modify the code below.
// If there is an overflow in the multiplication operation
// then a System.OverflowException is thrown.
public class Calculator
{
    public int Multiply(int x, int y)
    {
        checked
        {
            return x * y;
        }
    }
}
