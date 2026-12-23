using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    public class ReverseString
    {
        public static void DoReverseString()
        {
            string s = "Hello";
            char[] chars = s.ToCharArray();

            int left = 0;
            int right = s.Length - 1;
            char temp;

            while( left < right)
            {
                temp = chars[left];
                chars[left] = chars[right];
                chars[right] = temp;

                left++;
                right--;
            }
            s=new string(chars);
            Console.WriteLine(s);
        }
    }
}
