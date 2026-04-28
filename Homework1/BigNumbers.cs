using System;
using System.Text;

namespace Homework1
{
    internal class BigNumbers
    {
        public static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s))
                return "0";

            foreach (char c in s)
            {
                if (c < '0' || c > '9')
                    return "0";
            }

            int i = 0;
            while (i < s.Length - 1 && s[i] == '0')
                i++;

            return s.Substring(i);
        }
        public static string Add(string a, string b) 
        {
            a = Normalize(a);
            b = Normalize(b);

            int i = a.Length - 1; 
            int j = b.Length - 1;
            int carry = 0;

            string result = "";

            while (i >= 0 || j >= 0 || carry != 0)
            {
                int x = i >= 0 ? a[i] - '0' : 0; 
                int y = j >= 0 ? b[j] - '0' : 0; 

                int sum = x + y + carry; 

                result = (sum % 10) + result; 
                carry = sum / 10; 

                i--; 
                j--; 
            }

            return result;
        }
        public static int Compare(string a, string b)
        {
            a = Normalize(a);
            b = Normalize(b);

            if (a.Length > b.Length) return 1;
            if (a.Length < b.Length) return -1;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] > b[i]) return 1;
                if (a[i] < b[i]) return -1;
            }

            return 0;
        }
        public static string Subtract(string a, string b) 
        {
            a = Normalize(a); 
            b = Normalize(b); 

            if (Compare(a,b) < 0)
                return "0";

            int i = a.Length - 1; 
            int j = b.Length - 1; 
            int borrow = 0;

            string result = "";

            while (i >= 0)
            {
                int x = (a[i] - '0') - borrow; 
                int y = j >= 0 ? (b[j] - '0') : 0;

                if (x < y)
                {
                    x += 10;
                    borrow = 1;
                }
                else
                    borrow = 0;

                int diff = x - y;
                result = diff + result;

                i--;
                j--;
            }

            return Normalize(result);
        }

        public static string Multiply(string a, string b)
        {
            a = Normalize(a);
            b = Normalize(b);

            if (a == "0" || b == "0")
                return "0";

            int[] result = new int[a.Length + b.Length];

            for (int i = a.Length - 1; i >= 0; i--)
            {
                for (int j = b.Length - 1; j >= 0; j--)
                {
                    int mul = (a[i] - '0') * (b[j] - '0');

                    int sum = result[i + j + 1] + mul;

                    result[i + j + 1] = sum % 10;
                    result[i + j] += sum / 10;
                }
            }

            StringBuilder sb = new StringBuilder(result.Length);
            foreach (int digit in result)
                sb.Append(digit);

            return Normalize(sb.ToString());
        }
    }
}
