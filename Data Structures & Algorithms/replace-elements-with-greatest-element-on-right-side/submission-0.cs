public class Solution 
{
    public int[] ReplaceElements(int[] arr) 
    {
        int maxPosition = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            int max = 0;

            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[j] > max)
                {
                    max = arr[j];
                    maxPosition = j;
                }
            }
            if (i == arr.Length - 1)
            {
                arr[i] = -1;
            }
            else
            {
                arr[i] = max;
            }
        }

        return arr;
    }
}