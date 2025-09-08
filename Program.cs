using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Number.ReturnEvenNumbers();
    }
}

public class Number
{
    public static void ReturnEvenNumbers()
    {
        StringBuilder evennumber = new StringBuilder(2, 200);
        for (int i = 4; i < 100; i += 2)
        {
            evennumber.Append(i);
            evennumber.Append(" ");
            
        }
        Console.WriteLine(evennumber.ToString());
    }
}