public class Solution 
{
    public int RemoveElement(int[] nums, int val) 
    {
        int writeIndex = 0;
        int k = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != val)
            {
                nums[writeIndex++] = nums[i];
                k++;
            }
        }

        return k;
    }
}