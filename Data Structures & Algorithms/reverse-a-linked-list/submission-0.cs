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
