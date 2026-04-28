using System;

namespace Homework1
{
    internal class IEEE754
    {
        public static string FloatToBinary(float value, bool format = false)
        {
            if (value == 0)
                return format ? "0 | 00000000 | 00000000000000000000000"
                              : "00000000000000000000000000000000";

            int sign = value < 0 ? 1 : 0;

            if (value < 0)
                value = -value;

            int integer = (int)value;
            float fraction = value - integer;

            string intBinary = "";
            while (integer > 0)
            {
                intBinary = (integer % 2) + intBinary;
                integer /= 2;
            }

            string fracBinary = "";
            int limit = 30;
            while (fraction > 0 && limit-- > 0)
            {
                fraction *= 2;
                if (fraction >= 1)
                {
                    fracBinary += "1";
                    fraction -= 1;
                }
                else
                    fracBinary += "0";
            }

            int exp;
            string mantissa;

            if (intBinary.Length > 0)
            {
                exp = intBinary.Length - 1;
                mantissa = intBinary.Substring(1) + fracBinary;
            }
            else
            {
                int firstOne = fracBinary.IndexOf('1');
                exp = -(firstOne + 1);
                mantissa = fracBinary.Substring(firstOne + 1);
            }

            int storedExponent = exp + 127;

            string exponentBinary = "";
            for (int i = 0; i < 8; i++)
            {
                exponentBinary = (storedExponent % 2) + exponentBinary;
                storedExponent /= 2;
            }

            if (mantissa.Length > 23)
                mantissa = mantissa.Substring(0, 23);
            else
                mantissa = mantissa.PadRight(23, '0');

            string result = sign + exponentBinary + mantissa;

            if (format)
                return $"{sign} | {exponentBinary} | {mantissa}";

            return result;
        }
        public static float BinaryToFloat(string input)
        {
            if (string.IsNullOrEmpty(input))
                throw new ArgumentException("Input is empty.");

            string bits = "";

            foreach (char c in input)
            {
                if (c == '0' || c == '1')
                    bits += c;
                else if (c != ' ' && c != '|')
                    throw new ArgumentException("Invalid character in input. Only 0, 1, space, and '|' are allowed.");
            }

            if (bits.Length != 32)
                throw new ArgumentException("Input must contain exactly 32 bits.");

            int sign = bits[0] == '1' ? -1 : 1;

            int storedExponent = 0;

            int powerValue = 1;

            for (int i = 8; i >= 1; i--)
            {
                int bit = bits[i] - '0';

                if (bit == 1)
                    storedExponent += powerValue;

                powerValue *= 2;
            }

            int exponent = storedExponent - 127;

            float mantissa = 1.0f;
            float weight = 0.5f;

            for (int i = 9; i < 32; i++)
            {
                if (bits[i] == '1')
                    mantissa += weight;

                weight /= 2;
            }

            float result = mantissa;

            if (exponent > 0)
            {
                for (int i = 0; i < exponent; i++)
                    result *= 2;
            }
            else
            {
                for (int i = 0; i < -exponent; i++)
                    result /= 2;
            }

            return sign * result;
        }
        public static string DoubleToBinary(double value, bool format = false)
        {
            if (value == 0)
                return format
                    ? "0 | 00000000000 | 0000000000000000000000000000000000000000000000000000"
                    : "0000000000000000000000000000000000000000000000000000000000000000";

            int sign = value < 0 ? 1 : 0;

            if (value < 0)
                value = -value;

            long integer = (long)value;
            double fraction = value - integer;

            string intBin = "";
            while (integer > 0)
            {
                intBin = (integer % 2) + intBin;
                integer /= 2;
            }

            string fracBinary = "";
            int limit = 60;
            while (fraction > 0 && limit-- > 0)
            {
                fraction *= 2;
                if (fraction >= 1)
                {
                    fracBinary += "1";
                    fraction -= 1;
                }
                else
                    fracBinary += "0";
            }

            int exp;
            string mantissa;

            if (intBin.Length > 0)
            {
                exp = intBin.Length - 1;
                mantissa = intBin.Substring(1) + fracBinary;
            }
            else
            {
                int firstOne = fracBinary.IndexOf('1');
                exp = -(firstOne + 1);
                mantissa = fracBinary.Substring(firstOne + 1);
            }

            int storedExponent = exp + 1023;

            string exponentBinary = "";
            for (int i = 0; i < 11; i++)
            {
                exponentBinary = (storedExponent % 2) + exponentBinary;
                storedExponent /= 2;
            }

            if (mantissa.Length > 52)
                mantissa = mantissa.Substring(0, 52);
            else
                mantissa = mantissa.PadRight(52, '0');

            string result = sign + exponentBinary + mantissa;

            if (format)
                return $"{sign} | {exponentBinary} | {mantissa}";

            return result;
        }
        public static double BinaryToDouble(string input)
        {
            if (string.IsNullOrEmpty(input))
                throw new ArgumentException("Input is empty.");

            string bits = "";

            foreach (char c in input)
            {
                if (c == '0' || c == '1')
                    bits += c;
                else if (c != ' ' && c != '|')
                    throw new ArgumentException("Invalid character in input. Only 0, 1, space, and '|' are allowed.");
            }

            if (bits.Length != 64)
                throw new ArgumentException("Input must contain exactly 64 bits.");

            int sign = bits[0] == '1' ? -1 : 1;

            int storedExponent = 0;
            int powerValue = 1;

            for (int i = 11; i >= 1; i--)
            {
                int bit = bits[i] - '0';

                if (bit == 1)
                    storedExponent += powerValue;

                powerValue *= 2;
            }

            int exponent = storedExponent - 1023;

            double mantissa = 1.0;
            double weight = 0.5;

            for (int i = 12; i < 64; i++)
            {
                if (bits[i] == '1')
                    mantissa += weight;

                weight /= 2;
            }

            double result = mantissa;

            if (exponent > 0)
            {
                for (int i = 0; i < exponent; i++)
                    result *= 2;
            }
            else
            {
                for (int i = 0; i < -exponent; i++)
                    result /= 2;
            }

            return sign * result;
        }
    }
}
