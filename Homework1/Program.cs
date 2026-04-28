using System;
using System.ComponentModel;

namespace Homework1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            // Task 1
            float x = 12.375f;
            double d = 12.375;

            string fToB = IEEE754.FloatToBinary(x, true);
            Console.WriteLine(fToB);

            float bToF = IEEE754.BinaryToFloat(fToB);
            Console.WriteLine(bToF);

            string dToB = IEEE754.DoubleToBinary(d, true);
            Console.WriteLine(dToB);

            double bToD = IEEE754.BinaryToDouble(dToB);
            Console.WriteLine(bToD);

            // Task 2

            //step 1 - showing the problem
            int a = int.MaxValue;
            Console.WriteLine(unchecked(a + 1)); // -2147483648

            long b = long.MaxValue;
            Console.WriteLine(unchecked(b + 1)); // -9223372036854775808

            // step 2 - custom methods usage
            string sum = BigNumbers.Add("9999", "1");
            Console.WriteLine("Add: " + sum);   

            string diff = BigNumbers.Subtract("10000", "1");
            Console.WriteLine("Subtract: " + diff); 

            string mul = BigNumbers.Multiply("123", "456");
            Console.WriteLine("Multiply: " + mul);


            // Task 3
            MyList l = new MyList();

            l.Add(4);
            l.Add(10);
            l.Add(20);
            l[1] = 99;

            Console.WriteLine(l[1]); 

            l.Print();

            if (l.TryGet(2, out int value))
                Console.WriteLine("TryGet: " + value);

            l.AddRange(new int[] { 10, 20, 30, 40 });

            l.Print();

            Console.WriteLine("Index of 30: " + l.IndexOf(30));

            Console.WriteLine("Contains 20: " + l.Contains(20));
            Console.WriteLine("Contains 100: " + l.Contains(100));

            l.Remove(20);

            Console.WriteLine("After remove:");
            l.Print();
        }
        
    }
}
