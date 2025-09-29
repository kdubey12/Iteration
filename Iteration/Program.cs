// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Numerics;
using System.Transactions;

static void Countdown(int n)
{
    for (int i = n; i >= 1; i--)
    {
        Console.WriteLine($"{i}!");
    }
    Console.WriteLine("Blast-off!");
}

static void Triangle()
{
    Console.WriteLine("Enter a number to generate a triangle.");
    if (!int.TryParse(Console.ReadLine(), out int n))
    {
        Console.WriteLine("Error!");
        return;
    }

    for (int i = 1; i <= n; i++)
    {
        Console.WriteLine(String.Concat(Enumerable.Repeat("*", i)));
    }
}

static void Grid()
{
    Console.WriteLine("Enter two values (x and y) space separated to generate a grid (in form: x y)");

    string[] inp = Console.ReadLine().Split(' ');

    if (inp.Length != 2 ||
        !int.TryParse(inp[0], out int x) ||
        !int.TryParse(inp[1], out int y))
    {
        Console.WriteLine("Error.");
        return;
    }

    if (x == 0 || y == 0)
    {
        return;
    }

    Console.WriteLine($"┌{string.Concat(Enumerable.Repeat("───┬", x - 1))}───┐");

    for (int j = 1; j < y; j++)
    {
        Console.WriteLine($"│{string.Concat(Enumerable.Repeat("   │", x))}");
        Console.WriteLine($"├{string.Concat(Enumerable.Repeat("───┼", x - 1))}───┤");
    }
    Console.WriteLine($"│{string.Concat(Enumerable.Repeat("   │", x))}");
    Console.WriteLine($"└{string.Concat(Enumerable.Repeat("───┴", x - 1))}───┘");

}

static void Ask()
{
    Console.WriteLine("Enter a number of how many real numbers you want to mean.");
    if (!int.TryParse(Console.ReadLine(), out int n))
    {
        Console.WriteLine("Error.");
        return;
    }

    int total = 0;

    for (int i = 0; i < n; i++)
    {
        if (!int.TryParse(Console.ReadLine(), out int s))
        {
            Console.WriteLine("Error");
            continue;
        }

        total += s;
    }

    Console.WriteLine($"The mean is {Math.Round((double)total / (double)n, 2)}.");
}

static bool IsPrime(int n)
{
    if (n <= 1 || n % 2 == 0)
    {
        return false;
    }
    if (n == 2)
    {
        return true;
    }
    int floor = (int)Math.Floor(Math.Sqrt(n));

    for (int i = 3; i <= floor; i += 2)
    {
        if (n % i == 0)
        {
            return false;
        }
    }
    return true;
}

static int SumDivisors(int n)
{
    int total = 1;

    for (int i = 0; i < n; i++)
    {
        if (n % i == 0)
        {
            total += i;
        }
    }

    return total;
}

static bool IsPerfect(int n)
{
    int total = SumDivisors(n);

    if (total == n)
    {
        return true;
    }

    return false;
}

static bool IsAbundant(int n)
{
    int total = SumDivisors(n);

    if (total > n)
    {
        return true;
    }

    return false;
}

static bool IsFriendly(int n, int p)
{
    double n_ratio = (double)(SumDivisors(n) / n);
    double p_ratio = (double)(SumDivisors(p) / p);

    if (n_ratio == p_ratio)
    {
        return true;
    }

    return false;
}

static bool CheckISBNValidity(string ISBN)
{
    int total = 0;

    for (int i = 10, j = 0; i >= 1 && j <= 9; i--, j++)
    {
        char curr = ISBN[j];
        if (curr == 'X')
        {
            total += 10;
        }
        else
        {
            total += (int)char.GetNumericValue(curr) * i;
        }
    }

    if (total % 11 == 0)
    {
        return true;
    }

    return false;
}

static bool BIO2003Q1()
{

    string ISBN = Console.ReadLine();

    int total = 0;

    int pos_multiplier = 1;

    for (int i = 10, j = 0; i >= 1 && j <= 9; i--, j++)
    {
        char curr = ISBN[j];
        if (curr == '?')
        {
            pos_multiplier = i;
            continue;
        }
        else if (curr == 'X')
        {
            total += 10;
            continue;
        }
        total += (int)char.GetNumericValue(curr) * i;
    }

    bool found = false;

    for (int x = 0; x <= 9; x++)
    {
        if ((total + (x * pos_multiplier)) % 11 == 0)
        {
            Console.WriteLine($"Missing Digit; {x}");
            found = true;
            break;
        }
    }

    if (!found)
    {
        Console.WriteLine("Missing digit; X");
    }
    return false;
}

string valid = "3201014525";

List<string> possibilities = new List<string>();

char[] chars = valid.ToCharArray();

for (int x = 0; x < valid.Length - 1; x++)
{
    for (int y = x + 1; y < valid.Length; y++)
    {
        char temp = chars[x];
        chars[x] = chars[y];
        chars[y] = temp;

        string new_test = new string(chars);

        if (CheckISBNValidity(new_test) == true && possibilities.Contains(new_test) == false)
        {
            possibilities.Add(new_test);
        }

        chars[y] = chars[x];
        chars[x] = temp;
    }
}

foreach (string i in possibilities)
{
    Console.WriteLine(i);
}
// b) 3540678654, 9514451570
// c) 2301014525 0201314525 3401012525 3200114525

static string ReverseWords(string inp)
{
    string result;
    string[] words = inp.Split(' ');
    string[] reversed = words.Reverse().ToArray();

    result = String.Join(' ', reversed);

    return result;
}

static ulong FindSmallestDoubleMove() // Takes 13 hours and didn't even work.
{
    ulong n = 10;

    char[] chars;

    while (true)
    {
        chars = n.ToString().ToCharArray();
        if (chars[0] >= chars[chars.Length - 1])
        {
            continue;
        }

        char temp = chars[0];
        chars[0] = chars[chars.Length - 1];
        chars[chars.Length - 1] = temp;

        ulong new_n = Convert.ToUInt64(new string(chars));

        if ((double)new_n / n == 2)
        {
            return n;
        }

        ++n;
    }
}

Console.WriteLine(FindSmallestDoubleMove());