using System.Collections;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace RandomCode
{
    public class Program
    {
        static void Main(string[] args)
        {
            //string []strs = { "5", "D", "+", "C" };
            int [][]nums = { new int[]{0, 2}, new int[]{2, 0}, new int[]{2, 2} };
            int []nums1 = { 3, 4, 5, 6, 1, 2 };
            int []nums2 = { 5, 7, 4 };
            //string Teststring = "([{}])";

            //var awnser = BinarySearchT(nums1,9);
            var awnser = SearchW(nums1,1);
            Console.WriteLine(awnser);

            //int x = 44;
            //var result = QickSort(nums,0,nums.Length-1);
            //Console.WriteLine(result);

            //var head1 = LinkedListTester.FromArray(new[] { 1, 2, 4 });
            //var head2 = LinkedListTester.FromArray(new[] { 1, 3, 5 });
            //var head3 = LinkedListTester.FromArray(new[] { 2, 6, 7 });

            //Console.WriteLine("Before:");
            //LinkedListTester.Print(head1);
            //LinkedListTester.Print(head2);
            //LinkedListTester.Print(head3);

            //var result = new Solution().MergeThreeLists(head1,head2,head3);
            ////Console.WriteLine(result);
            //Console.WriteLine("After:");
            //LinkedListTester.Print(result);
           void Merge1(int[] nums1, int m, int[] nums2, int n)
            {
                int index1 = m-1;
                int index2 = n-1;
                int iterationIndex = nums1.Length - 1;
                while(index1 >= 0 && index2>=0)
                {
                    if (nums1[index1] > nums2[index2])
                    {
                        nums1[iterationIndex] = nums1[index1];
                        index1--;
                        iterationIndex--;
                    }
                    else
                    {
                        nums1[iterationIndex] = nums2[index2];
                        index2--;
                        iterationIndex--;
                    }
                }

                while(index2>= 0)
                {
                    nums1[iterationIndex] = nums2[index2];
                    index2--;
                    iterationIndex--;
                }
            }
            // end

        }
        public static ListNode RemoveNthFromEnd(ListNode head, int n)
        {
            ListNode Dumy = new ListNode();
            Dumy.next = head;
            ListNode slow = Dumy;
            ListNode fast = Dumy;
            for (int i = 0; i < n; i++)
            {
                fast= fast.next;
            }
            while(fast!=null&&fast.next!=null)
            {
                fast = fast.next;
                slow = slow.next;
            }
            slow.next = slow.next.next;
            return Dumy.next;
        }


        public void ReorderList(ListNode head)
        {
            ListNode head1 = head;
            ListNode slow = head;
            ListNode fast = head.next;
            while(fast !=null && fast.next!=null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }
            ListNode newHead2 = slow.next; //thats the midle. 
            slow.next = null;

            ListNode PrevHead2 = null; // will be new head aver reversall
            while(newHead2!=null)
            {
                ListNode temp = newHead2.next;
                newHead2.next = PrevHead2;
                PrevHead2 = newHead2;
                newHead2 = temp;
            }

            while(PrevHead2!=null)
            {
                ListNode Temp1 = head1.next;
                ListNode Temp2 = PrevHead2.next;
                head1.next= PrevHead2;
                PrevHead2.next = Temp1;
                head1 = Temp1;
                PrevHead2=Temp2;
            }
            
        }
        public static int SearchW(int[] nums, int target)
        {
            int L = 0;
            int R = nums.Length - 1;
            int awnser = -1;
            while(L <= R)
            {
                int M=L+((R-L)/2);
                if (nums[M] ==target)
                    return M;
                if (nums[L] <= nums[M] ) //is L sorted if not check R
                {
                    if (nums[L] <= target && target < nums[M])
                    {
                        R = M - 1;
                    }
                    else
                    {
                        L = M + 1;
                    }
                }
                else
                {
                    if (nums[M]<target && target <= nums[R])
                    {
                        L = M + 1;
                    }
                    else
                    {
                        R = M - 1;
                    }
                }

            }
            return awnser;
        }

        public static int FindMin(int[] nums)
        {
            int startingPoint = 0;
            int endingPoint = nums.Length - 1;
            while(startingPoint < endingPoint)
            {
                int mid = startingPoint + (endingPoint - startingPoint) / 2;
                if (nums[mid]<nums[endingPoint])
                {
                    endingPoint = mid;
                }
                else
                {
                    startingPoint= mid+1;
                }

            }
            return nums[endingPoint];
        }
        public static ListNode ReverseListX2(ListNode head)
        {
            ListNode previous = null;
            while( head != null )
            {
                var temp = head.next;
                head.next = previous;
                previous = head;
                head = temp;
            }
            return previous;


        }

        public static int LargestRectangleArea(int[] heights)
        {
            int maxArea = 0;
            int lenght = heights.Length;
            var heightsColection = new Stack<(int Position, int Height)>();
            for (int i = 0; i < lenght; i++)
            {
                int start = heights[i];
                int startposition = i;
                while(heightsColection.Count > 0 && start < heightsColection.Peek().Height)
                {
                    var set = heightsColection.Pop();
                    int area = set.Height * (i - set.Position);
                    startposition = set.Position;
                    if (area > maxArea)
                        maxArea = area;
                }
                heightsColection.Push((startposition, start));
            }
            while (heightsColection.Count > 0 )
            {
                    var set = heightsColection.Pop();
                    int area = set.Height * (lenght - set.Position);
                    if(area > maxArea)
                        maxArea = area;
            }
            return maxArea;
        }

        public static int CarFleet(int target, int[] position, int[] speed)
        {
            var collection = new List<(int Position, double ArrivalTime)>();
            for (int i = 0; i < speed.Length; i++)
            {
                collection.Add((position[i],((double)(target - position[i])) / speed[i]));
            }

            collection.Sort((a, b) => b.Position.CompareTo(a.Position));
            double remberedtime = collection[0].ArrivalTime;
            int fleet = 1;
            foreach (var item in collection)
            {
                if(item.ArrivalTime > remberedtime)
                {
                    fleet++;
                    remberedtime = item.ArrivalTime;
                }
            }
            return fleet;

        }

        public static int[] DailyTemperaturesX(int[] temperatures)
        {
            int n = temperatures.Length;
            int[] awnser=new int[n];
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < n; i++)
            {
                int temperature = temperatures[i];
                while(stack.Count>0 && temperature > temperatures[stack.Peek()])
                {
                    int x = stack.Pop();
                    awnser[x]=i-x;
                }


                stack.Push(i);
            }
            return awnser;

        }
        public static int Trap(int[] height)
        {
            int maxRight  = height[height.Length-1];
            int maxLeft = height[0];
            int left = 0;
            int right = height.Length-1; 
            int TotalWater = 0;
            while(left!=right)
            {
                if (height[left]>height[right])
                {
                    right--;
                    if (maxRight > height[right])
                    {
                        TotalWater += maxRight - height[right];
                    }
                    else
                    {
                        maxRight = height[right];
                    }
                }
                else
                {
                    left++;
                    if (maxLeft > height[left])
                    {
                        TotalWater += maxLeft - height[left];
                    }
                    else
                        { maxLeft = height[left]; }
                }
            }


            return TotalWater;
        }

        public static int MinEatingSpeed(int[] piles, int h)
        {
            int begining = 1;
            int end = piles.Max();
            int MinSpeed = end;

            while(begining<=end)
            {
                int midle = begining+((end-begining)/2);
                int hours = 0;
                foreach(int i in piles)
                {
                    hours += (int)Math.Ceiling((double)i / midle);
                }
                if (hours <= h)
                {
                    end = midle - 1;
                    MinSpeed = midle;
                }
                else
                    begining = midle + 1;
            }

            return MinSpeed;

        }

        public static int GuessNumber(int n)
        {
            int begining = 1;
            int ending = n;

            while(begining<=ending)
            {
                int midle = begining +((ending-begining)/2);
                int gues = guess(midle);
                if (gues == 0)
                    return midle;
                else if (gues == 1)
                    begining = midle + 1;
                else
                    ending= midle - 1;
            }
            return n;

            
        }
        public static int guess(int nums)
        {
            return -1;
        }
        public static bool SearchMatrixROWS(int[][] matrix, int target)
        {
            int ROW = matrix.Length;
            int COLS = matrix[0].Length;

            int left = 0;
            int right = ROW * COLS - 1;

            while(left <= right)
            {
                int middle = left + ((right - left) / 2);
                int row = middle/COLS;
                int col = middle%COLS;
                if (matrix[row][col] > target)
                    right = middle - 1;
                else if (matrix[row][col] < target)
                    left = middle + 1;
                else
                    return true;
            }
            return false;



        }

        public static int BinarySearchT(int[] arr,int target)
        {
            int start = 0, end = arr.Length-1;
            while(start <= end)
            {
                int midle = (start + end) >>> 1;
                if (arr[midle]>target)
                    end = midle-1;
                else if (arr[midle]<target)
                    start = midle+1;
                else
                    return midle;
            }
            return 1;
        }






        public static void SortB(int[] nums)
        {
            int[] buccket = new int[3];
            for (int i = 0; i < nums.Length; i++)
            {
                buccket[nums[i]] += 1;
            }

            int pointer = 0;
            for (int i = 0; i < buccket.Length; i++)
            {
                for (int j = 0; j < buccket[i]; j++)
                {
                    nums[pointer] = i;
                    pointer++;
                }

            }
        }

        public static int[] SortB(int[] arr,int range)
        {
            int[] buccket=new int[range];
            for(int i=0;i<arr.Length;i++)
            {
                buccket[arr[i]] += 1;
            }

            int pointer = 0;
            for (int i = 0; i < buccket.Length; i++)
            {
                for(int j = 0; j < buccket[i]; j++)
                {
                    arr[pointer] = i;
                    pointer++;
                }
            
            }
            return arr;
        }

        public int[][] KClosest(int[][] points, int k)
        {
            int start = 0;
            int right=points.Length-1;

            while (start <= right)
            {
                int[] pivot = points[right];
                int pivotValue = Distance(pivot);
                int left = start;
                for (int i = left; i < right; i++)
                {
                    int pointDistance = Distance(points[i]);
                    if (pointDistance < pivotValue)
                    {
                        int[] temp = points[left];
                        points[left] = points[i];
                        points[i] = temp;
                        left++;
                    }
                }

                points[right] = points[left];
                points[left] = pivot;

                if (k - 1 == left)
                    return points.Take(k).ToArray();

                if (k - 1 < left)
                {
                    right = left - 1;

                }


                if (k - 1 > left)
                {
                    start = left + 1;
                }

            }

            return Array.Empty<int[]>();

            int Distance(int[] point)
            {
                return point[0] * point[0] + point[1] * point[1];
            }
        }

        void Merge1(int[] nums1, int m, int[] nums2, int n)
        {
                int[] tempAray = new int[nums1.Length];
                int tempindex = 0;

                int left = 0;
                int right = 0;


                while (left < m && right < n)
                {
                    if (nums1[left] < nums2[right])
                    {
                        tempAray[tempindex]=nums1[left];
                        left++;
                        tempindex++;
                    }
                    else
                    {
                        tempAray[tempindex] = nums2[right];
                        right++;
                        tempindex++;
                    }
                }
                while(left < m)
                {
                    tempAray[tempindex] = nums1[left];
                    left++;
                    tempindex++;
                }
                while(right < n)
                {
                    tempAray[tempindex] = nums2[right];
                    right++;
                    tempindex++;
                }

                for (int i = 0; i < nums1.Length; i++)
                {
                    nums1[i] = tempAray[i];
            }
        }


        public static int[] QickSort(int[] arr, int start, int end)
        {
            if (end - start + 1 <= 1)
            {
                return arr;
            }

            int pivot = arr[end];
            int left = start;

            for(int i = start; i < end; i++)
            {
                if(arr[i] < pivot)
                {
                    int temp = arr[left];
                    arr[left] = arr[i];
                    arr[i]= temp;
                    left++;
                }
            }

            arr[end] = arr[left];
            arr[left] = pivot;

            QickSort(arr, start, left - 1);
            QickSort(arr,left+1, end);

            return arr;
        }

        public static int[] MergeSort(int[] array,int start, int end)
        {
            if(end - start+1<=1)
                return array;
            int midle = (start + end) / 2; //can be moved by pointers to avoid ises with int out of bounds
            MergeSort(array, start, midle);
            MergeSort(array,midle+1, end);

            Merge(array, start, midle, end);
            return array;
        }

        // Merges two subarrays of arr[].
        // First subarray is arr[start..midle]
        // Second subarray is arr[midle+1..end]
        public static void Merge(int[] array,int start,int midle, int end)
        {
            int leftlenght = midle - start + 1;
            int rightlenght = end - midle;

            int left = start;
            int right = midle+1;

            int[] tempArr = new int[leftlenght + rightlenght];
            int tempArrindex = 0;
            while (left <= midle && right <= end)
            {
                if (array[left] <= array[right])
                {
                    tempArr[tempArrindex]=array[left];
                    tempArrindex++;
                    left++;
                }
                else
                {
                    tempArr[tempArrindex] = array[right];
                    tempArrindex++;
                    right++;
                }
            }

            while (left <= midle)
            {
                tempArr[tempArrindex] = array[left];
                tempArrindex++;
                left++;
            }
            while(right <= end)
            {
                tempArr[tempArrindex] = array[right];
                tempArrindex++;
                right++;
            }

            tempArrindex = 0;
            int startindex = start;
            while(startindex <= end)
            {
                array[startindex] = tempArr[tempArrindex];
                startindex++;
                tempArrindex++;
            }

        }






        public static int[] InsertSort(int[] unsorted)
        {
            for (int i = 1; i < unsorted.Length; i++)
            {
                int j = i;

                if (unsorted[i - 1] < unsorted[i])
                    continue;

                while (j!=0 && unsorted[j-1]>unsorted[j])
                {
                    int temp = unsorted[j-1];
                    unsorted[j-1]=unsorted[j];
                    unsorted[j]=temp;
                    j--;
                }
            }
            return unsorted; //now sorted 
        }

        public static int[] InsertSort2(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int j = i - 1;
                while (j >= 0 && arr[j + 1] < arr[j])
                {
                    int tmp = arr[j + 1];
                    arr[j + 1] = arr[j];
                    arr[j] = tmp;
                    j--;
                }
            }
            return arr;
        }

        public static int[] InsertSortkey(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] >key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j+1] = key;
            }
            return arr;
        }

        public static int MemoClimb(int n, Dictionary<int,int> memo)
        {
            if (n < 0) return 0;
            if (n == 0) return 1;

            if (memo.ContainsKey(n))
                return memo[n];

            memo[n] = MemoClimb(n - 1, memo) + MemoClimb(n - 2, memo);

            return memo[n];
        }


        public static int ClimbStairs(int n)
        {
            Dictionary<int,int> memo=new Dictionary<int,int>();
            return MemoClimb(n, memo);

        }

        public static int fibo(int iterations)
        {
            if (iterations==0) return 0;
            if (iterations==1) return 1;

            return fibo(iterations-1)+fibo(iterations-2);

        }

        public static int factroral(int x)
        {
            if (x == 0) return 1;
            return x*factroral(x-1);
        }


        #region Que

        public static int CountStudents(int[] students, int[] sandwiches)
        {
            int studentcount = students.Length;
            Queue<int> studentLine = new Queue<int>();
            foreach (var student in students)
            {
                studentLine.Enqueue(student);
            }
            foreach(int sandwitch in sandwiches)
            {
                int count = 0;
                while (count < studentcount && studentLine.Peek()!=sandwitch)
                {
                    studentLine.Enqueue(studentLine.Dequeue());
                    count++;
                }
                if(studentLine.Peek() == sandwitch)
                {
                    studentLine.Dequeue();
                    studentcount--;
                }
                else
                {
                    break;
                }
            }
            return studentcount;

        }

        #endregion

        #region myQueStack

        public class MyStack
        {
            private Queue<int> q;

            public MyStack()
            {
                q = new Queue<int>();
            }


            public void Push(int x)
            {
                q.Enqueue(x);
                for (int i = q.Count - 1; i >0; i--)
                {
                   q.Enqueue((int)q.Dequeue());
                }
            }

            public int Pop()
            {
                return q.Dequeue();
            }

            public int Top()
            {
                return (int)q.Peek();
            }

            public bool Empty()
            {
                return q.Count == 0;
            }
        }


        #endregion

        #region LinkedLists

        public class Solution
        {
            public ListNode ReverseList(ListNode head)
            {
                ListNode previous = null;
                while(head!=null)
                {
                    ListNode temp = head.next;
                    head.next = previous;
                    previous = head;
                    head = temp;
                }
                return previous;
            }

            public ListNode MergeTwoLists(ListNode list1, ListNode list2)
            {
                ListNode StartNode = new ListNode();
                ListNode MovingPointer = StartNode;
                while (list1 != null && list2 != null)
                {
                    if(list1.val< list2.val)
                    {
                        MovingPointer.next = list1;
                        list1 = list1.next;
                    }
                    else
                    {
                        MovingPointer.next = list2;
                        list2 = list2.next;
                    }
                    MovingPointer = MovingPointer.next;
                }
                if(list1!=null)
                MovingPointer.next=list1;
                if (list2 != null)
                    MovingPointer.next = list2;

                return StartNode.next;


            }

            public ListNode MergeThreeLists(ListNode list1, ListNode list2 , ListNode list3)
            {
                ListNode StartNode = new ListNode();
                ListNode MovingPointer = StartNode;
                while (list1!=null &&list2!=null && list3!=null)
                {
                    if(list1.val<=list2.val && list1.val<=list3.val)
                    {
                        MovingPointer.next = list1;
                        list1 = list1.next;
                    }
                    else if(list2.val <= list1.val && list2.val <= list3.val)
                    {
                        MovingPointer.next = list2;
                        list2=list2.next;
                    }
                    else
                    {
                        MovingPointer.next =list3;
                        list3 = list3.next;
                    }
                    MovingPointer = MovingPointer.next;

                }

                ListNode end=new ListNode();
                if (list1==null)
                    end = MergeTwoLists(list2, list3);
                if (list2==null)
                    end = MergeTwoLists(list1, list3);
                if (list3==null)
                    end = MergeTwoLists(list1, list2);

                MovingPointer.next = end;
                return StartNode.next;
            }

            public bool HasCycle(ListNode head)
            {
                ListNode slow = head;
                ListNode fast = head;
                while (fast != null && fast.next !=null)
                {
                    slow = slow.next;
                    fast = fast.next.next;
                    if (slow == fast)
                        return true;
                }
                return false;

            }
        }

        #endregion


        #region Stuff

        public static string LongestCommonPrefix(string[] strs)
        {
            if (strs == null || strs.Length == 0)
                return "";

            string prefix = "";

            for (int i = 0;i < strs[0].Length;i++)
            {
                for  (int j = 1;j < strs.Length;j++)
                {
                    if (i >= strs[j].Length || strs[j][i] != strs[0][i])
                        return prefix;
                }

                prefix = prefix + strs[0][i];
            }
            return prefix;

        }

        public static bool hasDuplicate(int[] nums)
        {
            var MainDictionary = new Dictionary<int,int>();
            foreach (int num in nums)
            {
                if (!MainDictionary.ContainsKey(num))
                {
                    MainDictionary.Add(num, num);
                }
                else
                    return true;
            }
            return false;

            // optional 
/* 
 *             var Dictionary = new Dictionary<int, int>();
foreach (int num in nums)
{
if(!Dictionary.TryAdd(num, 0))
{
    return true;
}
}
return false;*/

}

        public static bool IsAnagram(string s, string t)
        {
            if (s == null || t == null)
                return false;

            var DictionaryOne = new Dictionary<char,int>();
            var DictionaryTwo = new Dictionary<char,int>();
            foreach(char c in s)
            {
                if (DictionaryOne.ContainsKey(c))
                    DictionaryOne[c] +=1;
                else
                    DictionaryOne.TryAdd(c, 1);
            }
            foreach (char c in t)
            {
                if (DictionaryTwo.ContainsKey(c))
                    DictionaryTwo[c] += 1;
                else
                    DictionaryTwo.TryAdd(c, 1);
            }
            bool areEqual = DictionaryOne.OrderBy(kv => kv.Key).SequenceEqual(DictionaryTwo.OrderBy(kv => kv.Key));
            return areEqual;
        }

        public static  bool IsValidSudoku(char[][] board)
        {
            Dictionary<int, HashSet<char>> cols = new Dictionary<int, HashSet<char>>();
            Dictionary<int, HashSet<char>> rows = new Dictionary<int, HashSet<char>>();
            Dictionary<string, HashSet<char>> squares = new Dictionary<string, HashSet<char>>();

            for (int r = 0; r < 9 ; r++)
            {
                for (int c = 0; c<9;c++)
                {
                    if (board[r][c] == '.') continue;
                    string squere = (r / 3) + "," + (c / 3);

                    if ((rows.ContainsKey(r) && rows[r].Contains(board[r][c])) ||
                        (cols.ContainsKey(c) && cols[c].Contains(board[r][c])) ||
                        (squares.ContainsKey(squere) && squares[squere].Contains(board[r][c])))
                    {
                        return false;
                    }

                    if (!rows.ContainsKey(r)) rows[r] = new HashSet<char>();
                    if (!cols.ContainsKey(c)) cols[c] = new HashSet<char>();
                    if (!squares.ContainsKey(squere)) squares[squere] = new HashSet<char>();

                    rows[r].Add(board[r][c]);
                    cols[c].Add(board[r][c]);
                    squares[squere].Add(board[r][c]);

                }
            }
            return true;

        }

        public static bool IsPalindrome(string s)
        {
            int Start = 0;
            int End = s.Length - 1;
            while (Start < End)
            {
                while (Start < End && !char.IsLetterOrDigit(s[Start]))
                {
                    Start++; 
                }
                while (Start < End && !char.IsLetterOrDigit(s[End]))
                {
                    End--;
                }
                char left = char.ToLowerInvariant(s[Start]);
                char right = char.ToLowerInvariant(s[End]);

                if (left != right)
                    return false;

                Start++;
                End--;
            }
            return true;
        }

        public static int[] TwoSum(int[] numbers, int target)
        {
            int left = 0;
            int right = numbers.Length - 1;
            while (left < right)
            {
                int sum = numbers[left]+numbers[right];

                if (sum > target)
                    right--;
                if (sum < target)
                    left++;
                if (sum == target)
                   return new int[] { left+1, right+1 };
            }
            return new int[] { 0, 0 };
        }

        public static int MaxArea(int[] heights)
        {
            int left = 0;
            int right = heights.Length - 1;
            int maxArea = 0;
            while (left < right)
            {
                int area = 0;
                if (heights[left] > heights[right])
                {
                    area = heights[right] * (right - left);
                    right--;
                }
                else if (heights[left] <= heights[right])
                {
                    area = heights[left] * ( right - left);
                    left++;
                }
                if (area > maxArea)
                    maxArea = area;
            }
            return maxArea;
        }

        public static int MaxAreax(int[] heights)
        {
            int left = 0;
            int right = heights.Length - 1;
            int maxArea = 0;

            while (left < right)
            {
                int width = right - left;
                int height = Math.Min(heights[left], heights[right]);

                int area = width * height;

                if (area > maxArea)
                    maxArea = area;

                if (heights[left] < heights[right])
                    left++;
                else
                    right--;
            }

            return maxArea;
        }

        public static List<List<int>> ThreeSum(int[] nums)
        {
            Array.Sort(nums);
            List<List<int>> res = new List<List<int>>();

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > 0) break;
                if (i > 0 && nums[i] == nums[i - 1]) continue;

                int left = i + 1;
                int right = nums.Length - 1;
                while (left < right)
                {
                    int sum = nums[i] + nums[left] + nums[right];
                    if (sum > 0)
                    {
                        right--;
                    }
                    else if (sum<0)
                        left++;
                    else
                    {
                        res.Add(new List<int> { nums[i], nums[left], nums[right] });
                        left++;
                        right--;
                        while (left < right && nums[left] == nums[left - 1])
                        {
                            left++;
                        }
                    }
                }
            }
            return res;

        }
        #endregion

        #region BrowserhistoryHeep
        public class BrowserHistory
        {
            private Stack<string> backHistroy;
            private Stack<string> forwardHistory;
            public BrowserHistory(string homepage)
            {
                backHistroy = new Stack<string>();
                forwardHistory = new Stack<string>();
                backHistroy.Push(homepage);
            }

            public void Visit(string url)
            {
                backHistroy.Push(url);
                forwardHistory= new Stack<string>();
            }

            public string Back(int steps)
            {
                while (backHistroy.Count > 1 && steps>0)
                {
                    forwardHistory.Push(backHistroy.Pop());
                    steps --;
                }

                return backHistroy.Peek();
            }

            public string Forward(int steps)
            {
                while(forwardHistory.Count > 0 &&steps>0)
                {
                    backHistroy.Push(forwardHistory.Pop());
                    steps--;
                }
                return backHistroy.Peek();
            }
        }
        #endregion
        public static bool IsValid(string s)
        {
            if (s.Length % 2 != 0)
                return false;

            var openStack = new Stack<char>();
            Dictionary<char,char> dict = new Dictionary<char, char> 
            {
                {')','('}, // ( )
                {']','['}, // [ ]
                {'}','{'}  // { }
            };

            foreach(char  c in s)
            {
                if (dict.ContainsKey(c))
                {
                    if (openStack.Count > 0 && openStack.Peek() == dict[c])
                    {
                        openStack.Pop();
                    }
                    else
                        return false;
                }
                else 
                    openStack.Push(c);  
            }
            return openStack.Count == 0;
        }

        public static int EvalRPN(string[] tokens)
        {
            Stack<int> stack = new Stack<int>();
            foreach (string token in tokens)
            {
                switch (token)
                {
                    case "+":
                        stack.Push(stack.Pop() + stack.Pop());
                        break;
                    case "-":
                        int a = stack.Pop();
                        int b = stack.Pop();
                        stack.Push(b - a);
                        break;
                    case "*":
                        stack.Push(stack.Pop() * stack.Pop());
                        break;
                    case "/":
                        int c = stack.Pop();
                        int d = stack.Pop();
                        stack.Push((int)((double)d / c));
                        break;
                    default:
                        stack.Push(Convert.ToInt32(token));
                        break;
                }
            }
            return stack.Pop();
        }

        public static int[] DailyTemperatures(int[] temperatures)
        {
            int n = temperatures.Length;
            int[] result = new int[n];

            Stack<int[]> stack = new Stack<int[]>();
            for (int i = 0; i < n; i++)
            {
                int temp = temperatures[i];
                while(stack.Count>0 && temp > stack.Peek()[1])
                {
                    int[] pair = stack.Pop();
                    result[pair[0]] = i - pair[0];
                }

                stack.Push(new int[] { i, temp });
            }
            return result;
        }

        public static int Search(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            while (left <= right)
            {
                int Midle = left + ((right - left) >> 1);
                if (nums[Midle] == target)
                    return Midle;
                if (nums[Midle] > target)
                    right = Midle - 1;
                else
                    left = Midle+1;
            }
            return -1;
        }

        public static  bool SearchMatrix(int[][] matrix, int target)
        {
            int Rows = matrix.Length;
            int Col = matrix[0].Length;

            int top = 0;
            int bottom = Rows - 1;
            int Targetrow = 0;
            while(top<=bottom)
            {
                Targetrow= top + ((bottom - top) >> 1);
                if (target < matrix[Targetrow][0])
                    bottom = Targetrow - 1;
                else if (target > matrix[Targetrow][Col - 1])
                    top = Targetrow + 1;
                else
                    break;
                    
            }
            if(top>bottom)
                return false;

            int left = 0;
            int right = matrix[Targetrow].Length - 1;
            while (left <= right)
            {
                int Midle= left + ((right - left) >> 1);
                if (target == matrix[Targetrow][Midle])
                    return true;
                if (target < matrix[Targetrow][Midle])
                    right = Midle - 1;
                else
                    left= Midle+1;
            }
            return false;

        }

        public static int FindMaxConsecutiveOnes(int[] nums)
        {
            int maxAperance = 0;
            int aperance = 0;
            foreach(int x in nums)
            {
                if(x ==1)
                    aperance++;
                else if(x ==0)
                {

                    if (aperance > maxAperance)
                        maxAperance = aperance;
                    aperance = 0;
                }
            }
            return Math.Max(maxAperance, aperance);
        }

        public static int[] ReplaceElements(int[] arr)
        {
            int[] awnser= new int[arr.Length];
            awnser[awnser.Length - 1] = -1;
            for(int i =0; i <awnser.Length-1;i++)
            {
                int x = i + 1;
                awnser[i] = arr[x..].Max();
            }
            return awnser;
        }

        public int[] ReplaceElements2(int[] arr)
        {
            int n = arr.Length;
            int[] ans = new int[n];
            int rightMax = -1;
            for (int i = n - 1; i >= 0; i--)
            {
                ans[i] = rightMax;
                rightMax = Math.Max(arr[i], rightMax);
            }
            return ans;
        }

        public static int CalPoints(string[] operations)
        {
            Stack<int> baseball = new Stack<int>();

            foreach (string op in operations)
            {
                switch (op)
                {
                    case "+":
                        int first = baseball.Pop();
                        int second = baseball.Peek();
                        baseball.Push(first);
                        baseball.Push(first + second);
                        break;

                    case "C":
                        baseball.Pop();
                        break;

                    case "D":
                        baseball.Push(baseball.Peek() * 2);
                        break;

                    default:
                        baseball.Push(int.Parse(op));
                        break;
                }
            }

            return baseball.Sum();
        }

        public int MinEatingSpeedX(int[] piles, int h)
        {
            int left = 1;
            int right = piles.Max();
            int MinSpeed = right;

            while (left <= right)
            {
                int middle = left + ((right - left) >> 1);
                int Speed = 0;
                foreach (int i in piles)
                {
                    Speed += (int)Math.Ceiling((double)i / middle);
                }
                if (Speed <= h)
                {
                    MinSpeed=middle;
                    right = middle-1;
                }
                else 
                    left = middle+1;

            }
            return MinSpeed;
        }

    }


    public class MinStack
    {

        public Stack<int> MainStack { get; set; }
        public Stack<int> MinNumStack { get; set; }

        public MinStack()
        {
            MainStack = new Stack<int>();
            MinNumStack = new Stack<int>();
        }

        public void Push(int val)
        {
            MainStack.Push(val);
            if (MinNumStack.Count == 0 || MinNumStack.Peek() >= val)
                MinNumStack.Push(val);
        }

        public void Pop()
        {
            var i = MainStack.Pop();
            if (MinNumStack.Peek() == i)
                MinNumStack.Pop();
        }

        public int Top()
        {
            return MainStack.Peek();
        }

        public int GetMin()
        {
            return MinNumStack.Peek();
        }
    }



}
