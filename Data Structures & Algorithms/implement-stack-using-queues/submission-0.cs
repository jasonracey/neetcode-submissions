public class MyStack 
{
    Queue<int> first;
    Queue<int> second;

    public MyStack() 
    {
        first = new Queue<int>();
        second = new Queue<int>();
    }
    
    public void Push(int x) 
    {
        first.Enqueue(x);
    }
    
    public int Pop() 
    {
        // cannot dequeue here 3 > 2 > 1
        // dequeue returns 1 but we want to return 3
        // need to dequeue into second until the last item
        // 2 > 1
        // return that item
        // then enqueue back into first
        // 2 > 1
        while (first.Count > 1)
        {
            second.Enqueue(first.Dequeue());
        }

        var val = first.Dequeue();

        while (second.Count > 0)
        {
            first.Enqueue(second.Dequeue());
        }

        return val;
    }
    
    public int Top() 
    {
        // top is 3 here 3 > 2 > 1
        var top = 0;

        while (first.Count > 0)
        {
            var curr = first.Dequeue();
            if (first.Count == 0)
                top = curr;
            second.Enqueue(curr);
        }

        while (second.Count > 0)
        {
            first.Enqueue(second.Dequeue());
        }

        return top;
    }
    
    public bool Empty() 
    {
        return first.Count == 0;
    }
}

/**
 * Your MyStack object will be instantiated and called as such:
 * MyStack obj = new MyStack();
 * obj.Push(x);
 * int param_2 = obj.Pop();
 * int param_3 = obj.Top();
 * bool param_4 = obj.Empty();
 */