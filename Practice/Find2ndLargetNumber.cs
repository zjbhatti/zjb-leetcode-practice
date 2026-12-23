using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    public class Find2ndLargetNumber
    {
		public void Find2ndLargest()
		{
			Console.WriteLine("Hello World");
			int[] myint = { 25, 35, 5, 10, 40, 45 };

			int? largest = null;
			int? secondLargest = null;

			foreach (int num in myint)
				if (largest == null || num > largest)
				{
					secondLargest = largest;
					largest = num;
				}				
                else if  ( num > secondLargest)
                {
					secondLargest = num;			
				}

			Console.WriteLine(secondLargest);
		}
    }
}
