using System;
using System.Collections.Generic;
using System.Text;

namespace RandomCode.Double_Linked_lists
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode prev;

        public ListNode(int val = 0, ListNode next = null, ListNode prev = null)
        {
            this.val = val;
            this.next = next;
            this.prev = prev;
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

        public ListNode GetPreviousNode(int index)
        {
            ListNode curentPointer;
            if(size/2>=index)
            {
                curentPointer= head;
                for(int i = 0; i < index; i++)
                {
                    curentPointer = curentPointer.next;
                }
            }
            else
            {
                curentPointer = tail;
                for(int i = 0; i<size-index+1; i++)
                {
                    curentPointer = curentPointer.prev;
                }
            }
            return curentPointer;
        }
        public int Get(int index)
        {
            if (index < 0) return -1;
            if (index >= size) return -1;
            return GetPreviousNode(index).next.val;


        }

        public void AddAtHead(int val)
        {
            AddAtIndex(0, val);
        }

        public void AddAtTail(int val)
        {
            AddAtIndex(size, val);
        }

        public void AddAtIndex(int index, int val)
        {
            if (index > size || index < 0) return;
            ListNode node = new ListNode(val);
            ListNode prev = GetPreviousNode(index);
            ListNode next = prev.next;
            prev.next = node;
            node.prev = prev;
            next.prev = node;
            node.next = next;
            size++;
        }

        public void DeleteAtIndex(int index)
        {
            if (index >= size || index < 0) return;
            ListNode prev = GetPreviousNode(index);
            ListNode cur = prev.next;
            ListNode next = cur.next;
            prev.next = next;
            next.prev = prev;
            cur.next = null;
            cur.prev = null;
            size --;
        }
    }


    public class ListNode2
    {
        public string val;
        public ListNode2 prev, next;

        public ListNode2(string val, ListNode2 prev = null, ListNode2 next = null)
        {
            this.val = val;
            this.prev = prev;
            this.next = next;
        }
    }
    public class BrowserHistory
    {
        private ListNode2 cur;

        public BrowserHistory(string homepage)
        {
            cur=new ListNode2(homepage);
        }


        public void Visit(string url)
        {
            cur.next=new ListNode2(url, cur,null);
            cur=cur.next;
        }

        public string Back(int steps)
        {
            while (cur.prev!=null && steps>0)
            {
                cur=cur.prev;
                steps--;
            }
            return cur.val;
        }

        public string Forward(int steps)
        {
            while (cur.next!=null && steps>0)
            {
                cur=cur.next;
                steps--;
            }
            return cur.val;
        }
    }

}
