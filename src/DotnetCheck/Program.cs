namespace DotnetCheck;

public static class Program
{
    public static int Add(int a, int b) => a + b;

    public static int Main()
    {
        Console.WriteLine($"2 + 3 = {Add(2, 3)}");
        return 0;
    }
}
