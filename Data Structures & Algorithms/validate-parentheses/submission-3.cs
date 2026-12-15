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
            if (c == ']' && stack.Count > 0 && stack.Peek() == '[')
                stack.Pop();
            else if (c == '}' && stack.Count > 0 && stack.Peek() == '{')
                stack.Pop();
            else if (c == ')' && stack.Count > 0 && stack.Peek() == '(')
                stack.Pop();
            else
                stack.Push(c);
        }

        return stack.Count == 0;
    }
}
