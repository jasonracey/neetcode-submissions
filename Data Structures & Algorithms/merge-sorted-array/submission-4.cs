public class Solution 
{
    public void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        for (int i = m, j = 0; i < m + n; i++, j++)
        {
            nums1[i] = nums2[j];
        }

        MergeSort(nums1, 0, m + n - 1);
    }

    private void MergeSort(int[] arr, int l, int r)
    {
        if (l < r)
        {
            var m = (l+r)/2;
            MergeSort(arr, l, m);
            MergeSort(arr, m + 1, r);
            Stitch(arr, l, m, r); 
        }
    }

    private void Stitch(int[] arr, int l, int m, int r)
    {
        var leftLength = m - l + 1;
        var rightLength = r - m;

        var tempLeft = new int[leftLength];
        var tempRight = new int[rightLength];

        // l = 0, m = 1, r = 2
        // leftLength = 2, rightLength = 1
        // [3,5,2] -> [3,5] [2]
        for (int a = 0; a < leftLength; a++)
        {
            tempLeft[a] = arr[a + l];
        }
        for (int b = 0; b < rightLength; b++)
        {
            tempRight[b] = arr[b + m + 1]; // +1 because m is part of left array
        }

        int i = 0;
        int j = 0;
        int k = l;
        while (i < leftLength && j < rightLength)
        {
            if (tempLeft[i] <= tempRight[j])
            {
                arr[k] = tempLeft[i];
                i++;
            }
            else
            {
                arr[k] = tempRight[j];
                j++;
            }
            k++;
        }

        while (i < leftLength)
        {
            arr[k] = tempLeft[i];
            i++;
            k++;
        }

        while (j < rightLength)
        {
            arr[k] = tempRight[j];
            j++;
            k++;
        }
    }
}