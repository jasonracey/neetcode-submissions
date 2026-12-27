public class Solution 
{
    public void Merge(int[] nums1, int m, int[] nums2, int n) 
    {
        // append nums2 to nums1
        for (int i = m, j = 0; i < m + n && j < n; i++, j++)
        {
            nums1[i] = nums2[j];
        }

        // merge sort nums1
        MergeHelper(nums1, 0, m + n - 1);
    }

    private void MergeHelper(int[] arr, int l, int r)
    {
        if (l < r)
        {
            // midpoint of current range
            var m = (l + r)/2;

            MergeHelper(arr, l, m);
            MergeHelper(arr, m + 1, r);

            Stitch(arr, l, m, r);
        }
    }

    private void Stitch(int[] arr, int l, int m, int r)
    {
        // create temp arrays l and r
        var tempLeft = new int[m - l + 1];
        var tempRight = new int[r - m];

        // fill temp arrays
        for (var a = 0; a < tempLeft.Length; a++)
        {
            tempLeft[a] = arr[a + l]; // a -> a + l
        }
        for (var b = 0; b < tempRight.Length; b++)
        {
            tempRight[b] = arr[b + m + 1]; // b + m -> b + m + 1
        }

        // copy l and r into arr sorted order
        var i = 0; // tempLeft position
        var j = 0; // tempRight position
        var k = l; // arr position // 0 -> l
        while (i < tempLeft.Length && j < tempRight.Length)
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

        // copy any remaining l
        while (i < tempLeft.Length)
        {
            arr[k] = tempLeft[i];
            i++;
            k++;
        }

        // copy any remaining r
        while (j < tempRight.Length)
        {
            arr[k] = tempRight[j];
            j++;
            k++;
        }
    }
}