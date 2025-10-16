using System;

public class Program
{
    public static void Main()
    {
        const string MsgInput = "Enter temperature in Celsius:";
        const string MsgResult = "Temperature in Kelvin: ";

        double celsius, kelvin;

        Console.WriteLine(MsgInput);
        celsius = Convert.ToInt32(Console.ReadLine());

        kelvin = celsius + 273.15;

        Console.WriteLine(MsgResult + kelvin);
    }
}