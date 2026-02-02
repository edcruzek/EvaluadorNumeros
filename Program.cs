using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Por favor, introduce el primer número:");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Por favor, introduce el segundo número:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Por favor, introduce el tercer número:");
        int num3 = Convert.ToInt32(Console.ReadLine());

        int menor = Math.Min(num1, Math.Min(num2, num3));

        Console.WriteLine($"El número menor es: {menor}");

        if (IsPrime(menor))
        {
            Console.WriteLine($"El número {menor} es primo.");
        }
        else
        {
            Console.WriteLine($"El número {menor} no es primo.");
        }
    }

    // Function to check if a number is prime
    public static bool IsPrime(int number)
    {
        if (number <= 1)
        {
            return false;
        }
        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                return false;
            }
        }
        return true;
    }
}