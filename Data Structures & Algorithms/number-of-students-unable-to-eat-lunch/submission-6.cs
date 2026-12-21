public class Solution 
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val)
        {
            this.val = val;
        }
    }

    public int CountStudents(int[] students, int[] sandwiches) 
    {
        // create student list
        ListNode qhead = new ListNode(-1);
        ListNode qtail = qhead;
        var qsize = 0;
        for (var i = 0; i < students.Length; i++)
        {
            qtail.next = new ListNode(students[i]);
            qtail = qtail.next;
            qsize++;
        }

        // create sandwich list
        ListNode shead = new ListNode(-1);
        ListNode stail = shead;
        for (var i = 0; i < sandwiches.Length; i++)
        {
            stail.next = new ListNode(sandwiches[i]);
            stail = stail.next;
        }

        // iterate through queue while skips < queue size
        // skips resets when someone exits the queue
        var skips = 0;
        while (skips < qsize && qhead.next != null)
        {
            if (qhead.next.val == shead.next.val)
            {
                // if match dequeue the student
                var removed = qhead.next;
                qhead.next = removed.next;
                if (qtail == removed)
                    qtail = qhead;
                // and pop sand
                shead.next = shead.next.next;
                qsize--;
                skips = 0;
            }
            else
            {
                // else dequeue student and enqueue student
                var student = qhead.next;
                qhead.next = student.next;
                student.next = null;
                qtail.next = student;
                qtail = student;
                skips++;
            }
        }

        return skips;
    }
}