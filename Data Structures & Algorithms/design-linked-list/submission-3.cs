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
    private ListNode head;
    private ListNode tail;
    private int size;

    public MyLinkedList() 
    {
        head = new ListNode(0);
        tail = new ListNode(0);
        head.next = tail;
        tail.prev = head;
        size = 0;
    }
    
    public int Get(int index) 
    {
        if (index < 0 || index >= size) // index == size is 1 beyond last node
            return -1;

        var curr = head.next; // start at "0"

        for (var i = 0; i < index; i++) // < not <= because we are already at the first node when starting the loop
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
        add.prev = tail.prev;
        add.next = tail;
        tail.prev.next = add;
        tail.prev = add;
        size++;
    }
    
    public void AddAtIndex(int index, int val) 
    {
        if (index < 0 || index > size) // index == size is ok because we are adding at the end of the list
            return;

        var curr = head.next; // start at "0"

        for (var i = 0; i < index; i++) // < not <= because we are already at the first node when starting the loop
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
        if (index < 0 || index >= size) // index == size is not ok because we need to remove an item that already exists in the list
            return;

        var curr = head.next; // start at "0"

        for (var i = 0; i < index; i++) // < not <= because we are already at the first node when starting the loop
            curr = curr.next;
        
        curr.prev.next = curr.next;
        curr.next.prev = curr.prev;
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