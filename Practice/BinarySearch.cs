//Binary Search is nothing but the search algorithm which is used to find the target number in the sorted array.
//It works by repeatedly dividing the search interval in half.
//If the value of the target number is less than the middle element of the interval,
//it continues searching in the lower half, otherwise it continues searching in the upper half.
//This process continues until the target number is found or the search interval is empty.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    public class BinarySearch
    {
        public int Search(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            while( left<= right)
            {
                int mid = (left + right) / 2;
                if (nums[mid] == target)
                    return mid;
                if (target> nums[mid])
                    left= mid+1;
                else
                    right = mid - 1;

            }
            return -1;
        }
    }
}
