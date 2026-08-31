using System.Collections;
using System.Diagnostics.Metrics;

namespace RandomCode
{
    public class Program
    {
        static void Main(string[] args)
        {
            //string []strs = { "5", "D", "+", "C" };
            //int []nums = { 2, 4, 5, 3, 1, 2 };
            //string Teststring = "([{}])";

            //var awnser = CalPoints(strs);
            //Console.WriteLine(awnser);

            var head1 = LinkedListTester.FromArray(new[] { 1, 2, 4 });
            var head2 = LinkedListTester.FromArray(new[] { 1, 3, 5 });
            var head3 = LinkedListTester.FromArray(new[] { 2, 6, 7 });

            Console.WriteLine("Before:");
            LinkedListTester.Print(head1);
            LinkedListTester.Print(head2);
            LinkedListTester.Print(head3);

            var result = new Solution().MergeThreeLists(head1,head2,head3);
            //Console.WriteLine(result);
            Console.WriteLine("After:");
            LinkedListTester.Print(result);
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
                while(list1!=null && list2!= null)
                {
                    if(list1.val<list2.val)
                    {
                        ListNode temp = list1.next;
                        MovingPointer.next = list1;
                        list1 = temp;
                    }
                    else
                    {
                        ListNode temp = list2.next;
                        MovingPointer.next = list2;
                        list2 = temp;
                    }
                    MovingPointer = MovingPointer.next;
                }
                if(list1!=null)
                 MovingPointer.next=list1;
                if(list2!=null)
                 MovingPointer.next=list2;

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
                while (fast!=null && fast.next!=null)
                {
                    slow = slow.next;
                    fast = fast.next.next;
                    if(slow==fast)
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

        public int MinEatingSpeed(int[] piles, int h)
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
