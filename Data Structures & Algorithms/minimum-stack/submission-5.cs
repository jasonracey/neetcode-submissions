public class MinStack
{
    private readonly Stack<int> stack;
    private readonly Stack<int> min;

    public MinStack() 
    {
        stack = new Stack<int>();
        min = new Stack<int>();
    }
    
    public void Push(int val) 
    {
        if (min.Count == 0 || val <= min.Peek())
            min.Push(val);
        stack.Push(val);
    }
    
    public void Pop() 
    {
        if (min.Peek() == stack.Peek())
            min.Pop();
        stack.Pop();
    }
    
    public int Top() 
    {
        return stack.Peek();
    }
    
    public int GetMin() 
    {
        // the *current* min in O(1)
        // [1][2][0][0]
        // [1][0][0]
        return min.Peek();
    }
}
