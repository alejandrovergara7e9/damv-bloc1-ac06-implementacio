using System;

public class RectangleArea
{
    public static void Main()
    {
        const string MsgInputWidth = "Enter the width of the rectangle:";
        const string MsgInputHeight = "Enter the height of the rectangle:";
        const string MsgResult = "The area of the rectangle is: ";

        double width, height, area;

        Console.WriteLine(MsgInputWidth);
        width = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine(MsgInputHeight);
        height = Convert.ToInt32(Console.ReadLine());

        area = width * height;

        Console.WriteLine(MsgResult + area);
    }
}