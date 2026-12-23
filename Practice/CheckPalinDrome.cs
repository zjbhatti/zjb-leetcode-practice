using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//this is the program to check the Palindrome string with two pointer moves
//palindrome is a string that reads the same forwards and backwards
namespace Practice
{
    public class CheckPalinDrome
    {
        public static bool CheckPalinDromeString()
        {
            string s = "sabcbas";
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                if (s[left] != s[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
         
    }
}
