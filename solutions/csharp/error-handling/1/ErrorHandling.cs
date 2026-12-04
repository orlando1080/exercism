using System;

public static class ErrorHandling
{
    public static void HandleErrorByThrowingException() => throw new Exception();

    public static int? HandleErrorByReturningNullableType(string input)
    {
        if (int.TryParse(input, out int result))
        {
            return result; // Success: Return the parsed integer
        }

        return null; // Failure: Return null to indicate an error
    }

    public static bool HandleErrorWithOutParam(string input, out int result) => int.TryParse(input, out result);

    public static void DisposableResourcesAreDisposedWhenExceptionIsThrown(IDisposable disposableObject)
    {
        try
        {
            // Simulate some operation that might throw an exception
            throw new Exception("Something went wrong!");
        }
        finally
        {
            // Dispose of the disposable resource in the finally block
            disposableObject.Dispose();
        }
    }
}