using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USJP_IndustrialSesstion_2025_II.Learning.Util
{
    internal class RandomGenerator
    {
        private static readonly char[] chars = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
        private static readonly Random random = new Random();

        public static string GetRandomString(int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative.");
            var sb = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                sb.Append(chars[random.Next(chars.Length)]);
            }
            return sb.ToString();
        }
    }
}
