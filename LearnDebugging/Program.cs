using System.Diagnostics;
Debug.WriteLine($"Entering {nameof(Fibonacci)} method");

int num = 5;
Debug.WriteLine($"We are looking for the {num}th number");
int result = Fibonacci(num);
Console.WriteLine(result);

static int Fibonacci(int n)
{
    int n1 = 0;
    int n2 = 1;
    int sum;

    for (int i = 2; i <= n; i++)
    {
        sum = n1 + n2;
        n1 = n2;
        n2 = sum;
        Debug.WriteLineIf(sum == 1, $"sum is 1, n1 is {n1}, n2 is {n2}");
    }
    Debug.Assert(n2 == 6, $"The return value is not 6 and it should be.");
    return n == 0 ? n1 : n2;
}