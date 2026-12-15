/*
Assignment6.1.3
Given an integer array nums, move all 0's to the end of it while maintaining the relative order of the non-zero elements.

Note that you must do this in-place without making a copy of the array. 

Example 1:

Input: nums = [0,1,0,3,12]
Output: [1,3,12,0,0]
Example 2:

Input: nums = [0]
Output: [0]
*/

using System;
using System.Collections.Generic;

public class Program
{
    public static void MoveZeroes(int[] nums)
    {
        int count = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                int temp = nums[count];
                nums[count] = nums[i];
                nums[i] = temp;
                count++;
            }
        }
    }
    static void Main()
    {
        int[] nums1 = { 0, 1, 0, 3, 12 };
        Program.MoveZeroes(nums1);
        Console.WriteLine(string.Join(",", nums1)); // Output: [1,3,12,0,0]
        int[] nums2 = { 0 };
        Program.MoveZeroes(nums2);
        Console.WriteLine(string.Join(",", nums2)); // Output: [0]
    }
}

