/*
Assignment6.3
You are developing a program to manage a call queue of customers using the Queue  in C#. 
The program creates a queue of callers and demonstrates the functionality of enqueueing elements into the queue and iterating over the elements and dequeuing. 
*/

using System;
using System.Collections.Generic;

class Program
    {
        static void Main(string[] args)
        {
            // Create a queue to hold callers
            Queue<string> callQueue = new Queue<string>();


            // Enqueue some callers into the queue
            callQueue.Enqueue("Caller 1");
            callQueue.Enqueue("Caller 2");
            callQueue.Enqueue("Caller 3");
         
            Console.WriteLine("Current Call Queue:");

            foreach (var caller in callQueue)
            {
                Console.WriteLine(caller);
            }

            // Dequeue a caller from the queue
            string dequeuedCaller = callQueue.Dequeue();
            Console.WriteLine($"\nDequeued: {dequeuedCaller}");
            Console.WriteLine("\nCall Queue after Dequeue:");

            foreach (var caller in callQueue)
            {
                Console.WriteLine(caller);
            }


            // Peek at the next caller without removing them from the queue
            string nextCaller = callQueue.Peek();
            Console.WriteLine($"\nNext Caller in Queue: {nextCaller}");
        }
    }


