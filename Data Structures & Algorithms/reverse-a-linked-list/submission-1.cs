/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        if (head?.next == null)
            return head;
        
        var curr = ReverseList(head.next);

        head.next.next = head;
        head.next = null;

        return curr;
    }

    public ListNode ReverseListAgain(ListNode head)
    {
        // check if we're at the end
        if (head?.next == null)
            return head;

        // find and store last node
        var curr = ReverseList(head.next);

        // point 2 back at 1
        head.next.next = head;

        // point next to null
        head.next = null;

        // return last node
        return curr;
    }

    public ListNode ReverseListRec(ListNode head)
    {
        if (head?.next == null)
            return head;
        
        var reversed = ReverseListRec(head.next);

        head.next.next = head;
        head.next = null;

        return reversed;
    }

    public ListNode ReverseListIter(ListNode head) 
    {
        if (head == null)
            return null;

        var stack = new Stack<int>();

        var curr = head;
        while (curr != null)
        {
            stack.Push(curr.val);
            curr = curr.next;
        }

        ListNode reversed = new ListNode();

        ListNode rev = reversed;
        while (stack.Count > 0)
        {
            rev.val = stack.Pop();
            if (stack.Count > 0)
            {
                rev.next = new ListNode();
                rev = rev.next;
            }
        }

        return reversed;
    }
}
