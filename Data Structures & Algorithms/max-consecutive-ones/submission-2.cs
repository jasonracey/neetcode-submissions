public class Solution 
{
    public int FindMaxConsecutiveOnes(int[] nums) 
    {
        var max = 0;
        var count = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 1)
            {
                count++;
                if (count > max)
                {
                    max = count;
                }
            }
            else
            {
                count = 0;
                if (max >= (nums.Length - i - 1))
                {
                    break;
                }
            }
        }

        return max;
    }
}