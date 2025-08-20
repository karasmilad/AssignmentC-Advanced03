namespace AssignmentC_Advanced03
{
    internal class Program
    {
        static void ReverseElement(ref Queue<int> queue)
        {
            int queuecount = queue.Count;
            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < queuecount; i++)
            {
                stack.Push(queue.Dequeue());
            }
            int stackcount = stack.Count;
            for (int i = 0; i < stackcount; i++)
            {
                queue.Enqueue(stack.Pop());
            }
        }
        static bool IsBalanced(string input)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in input)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (stack.Count == 0) return false;

                    char top = stack.Pop();

                    if ((ch == ')' && top != '(') ||
                        (ch == '}' && top != '{') ||
                        (ch == ']' && top != '['))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }
        static void Main(string[] args)
        {
            #region Question01
            #region Enter Element In Qeueue
            //int capacity;
            //do
            //{
            //    Console.Write("Enter The Number Of Element in Stack : ");
            //}
            //while (!int.TryParse(Console.ReadLine(), out capacity));
            //Queue<int> queue = new Queue<int>(capacity);
            //for (int i = 0; i < capacity; i++)
            //{
            //    int element;
            //    do
            //    {
            //        Console.Write($"Enter Intger Element Number {i + 1}: ");
            //    }
            //    while (!int.TryParse(Console.ReadLine(), out element));
            //    queue.Enqueue(element);
            //}
            #endregion
            #region Print Elements
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine("---------------------");
            //ReverseElement(ref queue);
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion
            #region Question02
            #region Add Element In Stack
            Stack<char> stack = new Stack<char>();
            int capacity;
            do
            {
                Console.Write("Enter The Number OF Charcatres Input : ");
            }
            while (!int.TryParse(Console.ReadLine(), out capacity) || capacity <= 0);
            if (capacity % 2 == 0)
            {
                for (int i = 0; i < capacity; i++)
                {
                    char element;
                    bool isParsed;
                    do
                    {
                        Console.Write($"Enter Arrow Number {i + 1}: ");
                        isParsed = char.TryParse(Console.ReadLine(), out element);
                    }
                    while (string.IsNullOrEmpty(element.ToString()) || !isParsed ||
                           int.TryParse(element.ToString(), out _) || !(element == '{'
                           || element == '(' || element == ')' || element == '[' ||
                           element == ']' || element == '}'));
                    stack.Push(element);
                }
                #endregion
                foreach (var item in stack)
                {
                    Console.Write(item);
                }
                bool result = IsBalanced(stack?.ToString() ?? "Null");
                Console.WriteLine(result ? "Is Balanced" : "not Balanced"); 
            }
            else
            {
                Console.WriteLine("Not Balanced");
            }
            #endregion

        }
    }
}
