public class Solution 
{
    private int[] memo;

    public int ClimbStairs(int n)
    {
        memo = new int[n + 1];
        return ClimbStairsHelper(n);
    }

    private int ClimbStairsHelper(int n)
    {
        if (n <=1)
            return 1;
        
        if (memo[n] > 0)
            return memo[n];
        
        memo[n] = ClimbStairsHelper(n-1) + ClimbStairsHelper(n-2);

        return memo[n];
    }

    #region X
    // private int[] memo;

    // public int ClimbStairs(int n) 
    // {
    //     memo = new int[n + 1];
    //     return ClimbStairsHelper(n);
    // }

    // private int ClimbStairsHelper(int n)
    // {
    //     if (memo[n] > 0)
    //         return memo[n];

    //     if (n <= 1)
    //         return 1;
        
    //     memo[n] = ClimbStairsHelper(n - 2) + ClimbStairsHelper(n - 1);

    //     return memo[n];
    // }
    #endregion
}
