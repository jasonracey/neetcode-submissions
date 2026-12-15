public class ListNode
{
    public int val;
    public ListNode prev;
    public ListNode next;
    public ListNode(int val)
    {
        this.val = val;
    }
}

public class MyLinkedList 
{
    private int size;
    private ListNode head;
    private ListNode tail;

    public MyLinkedList()
    {
        size = 0;
        head = new ListNode(0);
        tail = new ListNode(0);
        head.next = tail;
        tail.prev = head;
    }
    
    public int Get(int index) 
    {
        if (index < 0 || index >= size)
            return -1;
        
        var curr = head.next;

        for (var i = 0; i < index; i++)
            curr = curr.next;
        
        return curr.val;
    }
    
    public void AddAtHead(int val) 
    {
        var add = new ListNode(val);

        add.next = head.next;
        add.prev = head;
        head.next.prev = add;
        head.next = add;

        size++;
    }
    
    public void AddAtTail(int val) 
    {
        var add = new ListNode(val);

        add.next = tail;
        add.prev = tail.prev;
        tail.prev.next = add;
        tail.prev = add;

        size++;
    }
    
    public void AddAtIndex(int index, int val) 
    {
        if (index < 0 || index > size)
            return;
        
        var curr = head.next;

        for (var i = 0; i < index; i++)
            curr = curr.next;
        
        var add = new ListNode(val);

        add.next = curr;
        add.prev = curr.prev;
        curr.prev.next = add;
        curr.prev = add;
        size++;
    }
    
    public void DeleteAtIndex(int index) 
    {
        if (index < 0 || index >= size)
            return;
        
        var curr = head.next;

        for (var i = 0; i < index; i++)
            curr = curr.next;
        
        curr.next.prev = curr.prev;
        curr.prev.next = curr.next;

        size--;
    }
}

/**
 * Your MyLinkedList object will be instantiated and called as such:
 * MyLinkedList obj = new MyLinkedList();
 * int param_1 = obj.Get(index);
 * obj.AddAtHead(val);
 * obj.AddAtTail(val);
 * obj.AddAtIndex(index,val);
 * obj.DeleteAtIndex(index);
 */