public class Solution 
{
    public int CalPoints(string[] operations) 
    {
        var rec = new List<int>(operations.Length);

        for (var i = 0; i < operations.Length; i++)
        {
            if (operations[i] == "+")
            {
                rec.Add(rec[^2] + rec[^1]);
            }
            else if (operations[i] == "C")
            {
                rec.RemoveAt(rec.Count - 1);
            }
            else if (operations[i] == "D")
            {
                rec.Add(rec[^1] * 2);
            }
            else
            {
                rec.Add(Convert.ToInt32(operations[i]));
            }
        }

        var sum = 0;

        foreach (var i in rec)
            sum += i;

        return sum;
    }
}