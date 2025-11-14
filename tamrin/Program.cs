using System.Numerics;
using System.Runtime.Intrinsics.X86;

string user = Console.ReadLine();
string[] users = user.Split('/');

int num1 = int.Parse(users[0]);
int num2 = int.Parse(users[1]);

List<int> num1M = new List<int>();
List<int> num2M = new List<int>();
List<int> BMM = new List<int>();

for (int i = 1; i <= num1; i++)
{
    if (num1 % i == 0)
    {
        num1M.Add(i);
    }
}

for (int i = 1; i <= num2; i++)
{
    if (num2 % i == 0)
    {
        num2M.Add(i);
    }
}

if (IsPrime(num1))
{
    num1M.Add(num1);
}

if (IsPrime(num2))
{
    num2M.Add(num2);
}

if (IsPrime(num1) && IsPrime(num2))
{
    Console.WriteLine($"{num1} / {num2}");
}
else
{
    foreach (var item in num1M)
    {
        foreach (var key in num2M)
        {
            if (item == key)
            {
                BMM.Add(key);
            }
        }
    }
    num1 = num1 / BMM[BMM.Count - 1];
    num2 = num2 / BMM[BMM.Count - 1];

    Console.WriteLine($"{num1} / {num2}");
}

bool IsPrime(int num)
{
    if (num > 1) {
        for (int i = 2; i <= Math.Sqrt(num); i++)
        {
            if (num % i == 0)
            {
                return false;
            }
        }
    }
    else
    {
        return false;
    }
        return true;
}