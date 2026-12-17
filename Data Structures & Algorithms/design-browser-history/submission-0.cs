public class ListNode
{
    public string url;
    public ListNode prev;
    public ListNode next;
    public ListNode(string url = null)
    {
        this.url = url;
    }
}

public class BrowserHistory 
{
    private ListNode head;
    private ListNode curr;
    private ListNode tail;

    public BrowserHistory(string homepage) 
    {
        head = new ListNode();
        tail = new ListNode();

        curr = new ListNode(homepage);

        head.next = curr;
        curr.prev = head;
        curr.next = tail;
        tail.prev = curr;
    }
    
    public void Visit(string url) 
    {
        var add = new ListNode(url);
        curr.next = add;
        add.prev = curr;
        add.next = tail;
        tail.prev = add;
        curr = add;
    }
    
    public string Back(int steps) 
    {
        for (var i = 0; i < steps; i++)
        {
            if (curr.prev == head)
                break;
            curr = curr.prev;
        }
        return curr.url;
    }
    
    public string Forward(int steps) 
    {
        for (var i = 0; i < steps; i++)
        {
            if (curr.next == tail)
                break;
            curr = curr.next;
        }
        return curr.url;
    }
}

/**
 * Your BrowserHistory object will be instantiated and called as such:
 * BrowserHistory obj = new BrowserHistory(homepage);
 * obj.Visit(url);
 * string param_2 = obj.Back(steps);
 * string param_3 = obj.Forward(steps);
 */