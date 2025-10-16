using System;

public class EuroToDollar
{
    public static void Main()
    {
        const double ExchangeRate = 1.12;
        const string MsgInput = "Enter amount in euros:";
        const string MsgResult = "Amount in dollars: ";

        double euros, dollars;

        Console.WriteLine(MsgInput);
        euros = Convert.ToInt32(Console.ReadLine());

        dollars = euros * ExchangeRate;

        Console.WriteLine(MsgResult + dollars);
    }
}