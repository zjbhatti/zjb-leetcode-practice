using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practice
{
    public class AddBinary
    {
        public void AddBinaryNumbers()
        {
            string result = "";
            string a = "1010";
            string b = "1011";
            int carry = 0;


            int i = a.Length - 1;
            int j = b.Length - 1;

            while (i >= 0 || j >= 0)
            {
                int digitA = i >= 0 ? a[i] - '0' : 0;
                int digitB = j >= 0 ? b[j] - '0' : 0;

                int sum = digitA + digitB + carry;
                int bit = sum % 2; 
                carry = sum / 2; 

                result = bit + result;

                i--;
                j--;



            }
            if (carry > 0)
            {
                result = carry + result;
            }

        }
    }   
}
