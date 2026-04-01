namespace UnitPatternLab;

internal class Program
{
    static void Main(string[] args)
    {
        // One unified pipeline, regardless of return type

        Pipeline.Execute(DoSomething);

        int result = Pipeline.Execute(DoSomethingAndReturnValue);

        Console.WriteLine($"Result: {result}");
    }

    //====================================================================

    public static void DoSomething()
    {
        Console.WriteLine("Doing something...");
    }

    public static int DoSomethingAndReturnValue()
    {
        Console.WriteLine("Doing something and returning a value...");
        return 42;
    }
}

//====================================================================

public static class Pipeline
{
    /*
    Goal:
    A single execution pipeline for:
        - methods that return a value
        - methods that do not return a value (void)
    In our example, we avoid the need for separate execution paths for void and value-returning methods.

    This becomes important for:
        - retry policies
        - logging wrappers
        - metrics
        - async pipelines

    Core idea:
    Everything is treated as Func<TResult>

    For void methods (Action):
    → we adapt them into Func<Unit>
    */

    public static TResult Execute<TResult>(Func<TResult> func)
    {
        // This is where retry / logging / etc. would live

        return func();
    }

    // An incoming void method (Action) will be...
    public static void Execute(Action action)
    {
        //...adapted into a Func<Unit> and executed through the same pipeline
        Execute(() =>
        {
            action();
            return Unit.Value;
        });
    }
}

//====================================================================

/*
Unit = representation of "no meaningful return value"

Comparable to:
- F# Unit
- functional libraries like LanguageExt

Why this exists:
Func<TResult> must always return something.
Void does not fit, so we adapt it.
*/

public readonly struct Unit
{
    public static readonly Unit Value = new();
}