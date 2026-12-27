public class Solution 
{
    public void Merge(int[] nums1, int m, int[] nums2, int n) 
    {
        // nums1 and nums2 are sorted increasing but might contain duplicates
        // nums1 has m elements to be merged and n elements set to 0
        // merge nums2 into nums1 sorted increasing wth possible duplicates
        // modify nums1 in place not copy into another array

        /*
        Input: nums1 = [10,20,20,40,0,0], m = 4, nums2 = [1,2], n = 2
        Output: [1,2,10,20,20,40]
        */
        
        // copy into single arr
        for (int i = m, j = 0; i < m + n && j < n; i++, j++)
        {
            nums1[i] = nums2[j];
        }

        // todo: is this in place?
        MergeSort(nums1, 0, m + n - 1);
    }

    private int[] MergeSort(int[] arr, int s, int e)
    {
        // guard condition
        if (s < e)
        {
            // get midpoint of current range (not entire array)
            var m = (s + e)/2;

            // mergesort left
            MergeSort(arr, s, m);

            // mergesort right
            MergeSort(arr, m + 1, e);

            // stitch
            Stitch(arr, s, m, e);
        }
        
        return arr;
    }

    // Merges two subarrays of arr[].
    // First subarray is arr[l..m]
    // Second subarray is arr[m+1..r]
    public static void Stitch(int[] arr, int l, int m, int r) {

        // Find lengths of two subarrays to be merged
        var leftLength = m - l + 1;
        var rightLength = r - m;

        // Create temp arrays
        var leftArr = new int[leftLength];
        var rightArr = new int[rightLength];

        // Copy the sorted left & right halfs to temp arrays
        for (int a = 0; a < leftLength; a++)
        {
            leftArr[a] = arr[a + l];
        }

        for (var b = 0; b < rightLength; b++)
        {
            rightArr[b] = arr[b + m + 1];
        }

        // initial indexes of left and right sub-arrays
        int i = 0; // index for left
        int j = 0; // index for right
        int k = l; // Initial index of merged subarray array

        // Merge the two sorted halfs into the original array
        while (i < leftLength && j < rightLength)
        {
            if (leftArr[i] <= rightArr[j])
            {
                arr[k] = leftArr[i];
                i++;
            }
            else
            {
                arr[k] = rightArr[j];
                j++;
            }
            k++;
        }

        // One of the halfs will have elements remaining

        // Copy remaining elements of L[] if any
        while (i < leftLength)
        {
            arr[k] = leftArr[i];
            k++;
            i++;
        }

        // Copy remaining elements of R[] if any
        while (j < rightLength)
        {
            arr[k] = rightArr[j];
            k++;
            j++;
        }
    }
}