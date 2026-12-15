public class ListNode 
{
    public int val;
    public ListNode prev;
    public ListNode next;
    public ListNode(int val) 
    {
        this.val = val;
        this.prev = null;
        this.next = null;
    }
}

public class MyLinkedList 
{
    private ListNode head; // dummy link to start, not a real node
    private ListNode tail; // dummy link to end, not a real node
    private int size;

    public MyLinkedList() 
    {
        head = new ListNode(0);
        tail = new ListNode(0);
        head.next = tail; // so we can insert nodes after
        tail.prev = head; // so we can insert nodes before
        size = 0;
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
        head.next.prev = add; // link old first node to new first node
        head.next = add; // point head at first node
        size++;
    }
    
    public void AddAtTail(int val) 
    {
        var add = new ListNode(val);
        add.prev = tail.prev;
        add.next = tail;
        tail.prev.next = add; // link old last node to new last node
        tail.prev = add; // point tail at last node
        size++;
    }
    
    public void AddAtIndex(int index, int val) 
    {
        if (index < 0 || index > size)
            return;

        if (index == 0)
        {
            AddAtHead(val);
            return;
        }
        
        if (index == size)
        {
            AddAtTail(val);
            return;
        }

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