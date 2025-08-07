using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace assignment02
{
    internal class Program
    {
        #region q3
        public static void reversetheelements(Queue<int> queue)
        {
            Stack<int> stack = new Stack<int>();

            foreach (int item in queue)
            {
                stack.Push(item);
            }
            foreach (int i in stack)
            {
                Console.WriteLine(i);

            }

        }
        #endregion

        //===================================================================
        #region q4 **
        public static bool IsBalanced(string parentheses)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in parentheses)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0)
                    {
                        return false;
                    }

                    char i = stack.Pop();

                    if ((c == ')' && i != '(') ||
                        (c == ']' && i != '[') ||
                        (c == '}' && i != '{'))
                    {
                        return false;
                    }
                }
            }
            return stack.Count == 0;
        }
        #endregion

        //===================================================================
        #region q5
        public static int[] RemoveDuplicates(int[] arr)
        {
            int[] array = new int[arr.Length];
            for (int x = 0; x < arr.Length; x++)
            {
                for (int y = x + 1; y < arr.Length; y++)
                {
                    if (arr[x] != arr[y])
                    {
                        // Shift elements to the left to remove the duplicate

                        array[x] = arr[x];

                        //Array.Resize(ref arr, arr.Length - 1);
                        y--; // Adjust index after removal
                    }
                }
            }



            return array;

        }
        #endregion


        //===================================================================
        #region q8

        public static void pushNumbers(int[] arr, int target)
        {
            Stack<int> intNumbers = new Stack<int>();
            foreach (int num in arr)
            {
                intNumbers.Push(num);
            }
            int count = 0;
            foreach (int number in intNumbers)
            {

                if (number == target)
                {
                    
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    break;
                }
                count++;
            }

            if(count == intNumbers.Count) Console.WriteLine("Target was not found");
        }

        #endregion


        //====================================================================
        #region q10
        public static void FindSublist(ArrayList list, int target)
        {
            for (int x = 0; x < list.Count; x++)
            {
                int sum = 0;

                for (int y = x; y < list.Count; y++)
                {
                    sum += (int)list[y];

                    if (sum == target)
                    {
                        Console.Write("Output: ");
                        for (int i = x; i <= y; i++)
                        {
                            Console.Write(list[i] + " ");
                        }
                        Console.WriteLine();
                        break; 
                    }

                    if (sum > target)
                    {
                        break;
                    }
                }
            }
            Console.WriteLine("No sublist found.");
        }
        #endregion


        //=====================================================================
        #region q11
        public static Queue<int> ReverseFirstKElements(Queue<int> queue, int k)
        {
            if (k <= 0 || k > queue.Count)
            {
                return queue; // Return the original queue if k is out of bounds
            }
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue()); // Dequeue first k elements and push them onto the stack
            }
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop()); // Pop from the stack and enqueue back to the queue
            }
            // Re-enqueue the remaining elements in the same order
            int remainingCount = queue.Count - k;
            for (int i = 0; i < remainingCount; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
            return queue;
        }
       
        #endregion


        //==================================================================
        //==================================================================
        static void Main(string[] args)
        {
            #region 1. Given an array  consists of  numbers with size N and number of queries, in each query you will be given an integer X, and you should print how many numbers in array that is greater than  X.
            //Console.WriteLine("enter range of numbers");
            //int.TryParse(Console.ReadLine(), out int n);
            //Console.WriteLine("enter range of queries");
            //int.TryParse(Console.ReadLine(), out int q);

            //int[] numbers = new int[n];
            //for (int i = 0; i < n; i++)// Read numbers from the user
            //{
            //    Console.WriteLine("enter number {0}", i + 1);
            //    int.TryParse(Console.ReadLine(), out numbers[i]);
            //}

            //for (int i = 0; i < q; i++)// Process each query
            //{
            //    Console.WriteLine("enter number");
            //    int.TryParse(Console.ReadLine(), out int k);
            //    int count = 0;
            //    foreach (int j in numbers)// For each query, count how many numbers are less than the given number
            //    {

            //        if (k < j)
            //        {
            //            count++;
            //        }

            //    }
            //    Console.WriteLine(count);
            //}


            #endregion



            //==================================================================
            #region 2. Given a number N and an array of N numbers. Determine if it's palindrome or not.xxxxxxxxxxxxxxxxxxxx


            #endregion


            //==================================================================
            #region 3. Given a Queue, implement a function to reverse the elements of a queue using a stack.
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);

            //Console.WriteLine("Original Queue:");
            //foreach (int item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("Reverse Queue:");
            //reversetheelements(queue);
            #endregion


            //==================================================================
            #region ** 4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
            //string parentheses = Console.ReadLine(); // Example input
            //if (IsBalanced(parentheses))
            //{
            //    Console.WriteLine("The parentheses are balanced.");
            //}
            //else
            //{
            //    Console.WriteLine("The parentheses are not balanced.");
            //}
            #endregion


            //==================================================================
            #region xxxxxxxxxxxxx 5. Given an array, implement a function to remove duplicate elements from an array.
            //string[] input = Console.ReadLine().Split();
            //int[] arr = Array.ConvertAll(input, int.Parse);
            //RemoveDuplicates(arr);
            //Console.WriteLine("Array after removing duplicates:");
            //foreach (int x in arr)
            //{
            //    Console.WriteLine(x);
            //}

            #endregion


            //==================================================================
            #region 6. Given an array list , implement a function to remove all odd numbers from it.

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 50, 45, 59, 1009, 1000 };
            //foreach (int num in numbers)
            //{
            //    if (num % 2 == 0)
            //    {

            //        Console.WriteLine(num);
            //        /* OR   Stack<int> stack = new Stack<int>();
            //        stack.Push(num);
            //        foreach (int i in stack)
            //        {
            //            Console.WriteLine(i);
            //        }*/
            //    }
            //}
            #endregion



            //==================================================================
            #region 7. Implement a queue that can hold different data types.And insert the following data:queue.Enqueue(1)queue.Enqueue(“Apple”)queue.Enqueue(5.28)

            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion



            //==================================================================
            #region 8. Create a function that pushes a series of integers onto a stack. 
            //int[] arr = { 1, 29, 35, 14, 85, 96, 7, 78, 9, 60 };
            //pushNumbers(arr, 7);
            #endregion


            //==================================================================
            #region 9. Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.

            //int[] arr1 = { 1, 2, 2, 1 };
            //int[] arr2 = { 2, 2 };
            //foreach (int y in arr1)
            //{
            //    foreach(int x in arr2)
            //    {
            //        if(y == x)
            //        {
            //            Console.WriteLine(y);                       
            //            break; // Break to avoid printing duplicates from arr1
            //        }
            //    }
            //}
            #endregion


            //==================================================================
            #region 10. Given an ArrayList of integers and a target sum, find if there is a contiguous sub list that sums up to the target.

            //ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            //FindSublist(list, 20);
            #endregion

            #region 11. Given a queue reverse first K elements of a queue, keeping the remaining elements in the same order 
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            ReverseFirstKElements(queue, 2);
            Console.WriteLine("Queue after reversing first K elements:");
            foreach (int item in queue)
            {
                Console.WriteLine(item);
            }

            #endregion

        }
    }
}
