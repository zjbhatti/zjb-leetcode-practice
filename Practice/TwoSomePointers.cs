using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// this program is used to find the two numbers in the sorted array which sum is equal to the target number.
// The logic is to use two pointers, one at the start of the array and one at the end of the array.
// if the sum of the two numbers is less than the target number, we move the left pointer to the right.
// and if the sum of the two numbers is greater than the target number, we move the right pointer to the left.
namespace Practice
{
    internal class TwoSomePointers
    {
        public static void TwoSumPointers()
        {
            int[] nums = { 1, 2, 3, 4, 6, 8 };
            int target = 14;
            int sum = 0;

            int left = 0;
            int right = nums.Length - 1;

            while (left < right)
            {
                sum = nums[left] + nums[right];
                if (sum == target)
                {
                    Console.WriteLine($"{nums[left]}, {nums[right]}");
                    return;
                }
                if (sum < target)
                    left++;
                else
                    right--;

            }
        }
    }
}
