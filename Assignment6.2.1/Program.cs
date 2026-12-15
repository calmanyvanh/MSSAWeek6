/*
Assignment6.2.1
Write a C# program to implement a stack by using array with push and pop operations. 
*/

/*

//using Array so overflow and underflow possible

class Stack
    {
        private int[] stackArray;
        private int top;
        private int maxSize;
        public Stack(int size)
        {
            maxSize = size;
            stackArray = new int[maxSize];
            top = -1;
        }
        public void Push(int value)
        {
            if (top >= maxSize - 1)
            {
                Console.WriteLine("Stack Overflow! Cannot push {0} onto the stack.", value);
                return;
            }
            stackArray[++top] = value; //move top pointer to add value
            Console.WriteLine("{0} pushed onto the stack.", value);
        }
        public int Pop()
        {
            if (top < 0)
            {
                Console.WriteLine("Stack Underflow! Cannot pop from an empty stack.");
                return -1; // empty stack
            }
            return stackArray[top--]; //move top pointer to remove value
    }
        public void Display()
        {
            if (top < 0)
            {
                Console.WriteLine("Stack is empty.");
                return;
            }
            Console.WriteLine("Stack elements:");
            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(stackArray[i]);
            }
        }
    }
}

*/


//using LinkedList so no overflow

class Stack
{
    private LinkedList<int> stackList;
    public Stack()
    {
        stackList = new LinkedList<int>();
    }
    public void Push(int value)
    {
        stackList.AddFirst(value);
        Console.WriteLine("{0} pushed onto the stack.", value);
    }
    public int Pop()
    {
        if (stackList.Count == 0)
        {
            Console.WriteLine("Stack Underflow! Cannot pop from an empty stack.");
            return -1; // empty stack
        }
        int value = stackList.First.Value;
        stackList.RemoveFirst();
        return value;
    }
    public void Display()
    {
        if (stackList.Count == 0)
        {
            Console.WriteLine("Stack is empty.");
            return;
        }
        Console.WriteLine("Stack elements:");
        foreach (var item in stackList)
        {
            Console.WriteLine(item);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Stack stack = new Stack();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        stack.Display();
        Console.WriteLine("Popped element: {0}", stack.Pop());
        stack.Display();
        stack.Push(40);
        Console.WriteLine("Popped element: {0}", stack.Pop());
        stack.Display();
    }
}
