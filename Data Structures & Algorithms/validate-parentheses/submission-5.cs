public class Solution 
{
    public bool IsValid(string s) 
    {
        // push everything
        // pop closing brackets
        // valid if stack is empty at end

        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (ShouldPop(stack, c, '[', ']'))
                stack.Pop();
            else if (ShouldPop(stack, c, '{', '}'))
                stack.Pop();
            else if (ShouldPop(stack, c, '(', ')'))
                stack.Pop();
            else
                stack.Push(c);
        }

        return stack.Count == 0;
    }

    private bool ShouldPop(Stack<char> s, char c, char open, char close)
    {
        return 
            c == close && 
            s.Count > 0 && 
            s.Peek() == open;
    }
}
