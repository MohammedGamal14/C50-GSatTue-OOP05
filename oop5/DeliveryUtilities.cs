using System;
using System.Collections.Generic;
using System.Text;


namespace oop5
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintSectionTitle(string title, char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
        }

        public static void PrintSystemTitle()
        {
            PrintSectionTitle("Smart Delivery Management System");
        }
    }
}
