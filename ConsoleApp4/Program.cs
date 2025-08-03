
using System;
using System.Diagnostics.Eventing.Reader;

namespace Carpets
{
    internal class Program
    {

        static void Main(string[] args)
        {
            int largeCost = 35;
            int smallCost = 25;
            double taxRate = 0.06;
            double CostBeforeTax;
            double CostAfterTax;
            Console.WriteLine("Enter the number of large carpets : ");
            int largeCount = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the number of small carpets : ");
            int smallCount = int.Parse(Console.ReadLine());
            CostBeforeTax =(smallCount*smallCost)+(largeCost*largeCount);
            double tax = CostBeforeTax * taxRate;
            CostAfterTax= CostBeforeTax + taxRate;
            Console.WriteLine($"number of small carpets ={smallCount}");
            Console.WriteLine($"number of large carpets ={largeCount}");
            Console.WriteLine($"cost for small carpets ={smallCost}");
            Console.WriteLine($"cost for large carpets ={largeCost}");
            Console.WriteLine($"cost before tax ={CostBeforeTax}");
            Console.WriteLine($"Tax ={taxRate}");
            Console.WriteLine($"cost after tax ={CostAfterTax}");
            Console.WriteLine("This estimate is valid for 30 day");








        }
    }
}
