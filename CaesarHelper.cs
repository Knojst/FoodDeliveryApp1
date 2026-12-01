using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text;

namespace FoodDeliveryApp.Helpers
{
    public static class CaesarHelper
    {
        private const int Shift = 3;

        public static string Encrypt(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var sb = new StringBuilder();
            foreach (var c in input)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    sb.Append((char)((c - baseChar + Shift) % 26 + baseChar));
                }
                else if (char.IsDigit(c))
                {
                    sb.Append((char)((c - '0' + Shift) % 10 + '0'));
                }
                else
                {
                    sb.Append(c); // +, -, пробел — без изменений
                }
            }
            return sb.ToString();
        }

        public static string Decrypt(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var sb = new StringBuilder();
            foreach (var c in input)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    sb.Append((char)((c - baseChar - Shift + 26) % 26 + baseChar));
                }
                else if (char.IsDigit(c))
                {
                    sb.Append((char)((c - '0' - Shift + 10) % 10 + '0'));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}