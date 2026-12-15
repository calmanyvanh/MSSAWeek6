/*
Assignment 6.1.1

Implement a single linked list with each node having a data property representing a house. 

Implement a list with 3 houses. You may add data in it like house number, brief address, type of house ( like Ranch, Colonial) . 
Each house (node) will be linked to next.

Give facility to the user to search a house by its number and then display the details. 
( Windows / Console)

 */

public class House
{
    public int Number { get; set; }
    public string Address { get; set; }
    public string Type { get; set; }
    public House Next { get; set; }

    public House(int number, string address, string type)
    {
        Number = number;
        Address = address;
        Type = type;
        Next = null;
    }
}

public class HouseLinkedList<T>
{
    private House head;
    public void AddHouse(int number, string address, string type)
    {
        House newHouse = new House(number, address, type);
        if (head == null)
        {
            head = newHouse;
        }
        else
        {
            House current = head;
            while (current.Next != null)
            {
                current = current.Next;
            }
            current.Next = newHouse;
        }
    }
    public void SearchHouse(int number)
    {
        House current = head;
        while (current != null)
        {
            if (current.Number == number)
            {
                Console.WriteLine($"House Number: {current.Number}, Address: {current.Address}, Type: {current.Type}");
                return;
            }
            current = current.Next;
        }

        Console.WriteLine("House not found.");

    }
    public void DisplayHouses()
    {
        House current = head;
        while (current != null)
        {
            Console.WriteLine($"House Number: {current.Number}, Address: {current.Address}, Type: {current.Type}");
            current = current.Next;
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        HouseLinkedList<House> houseList = new HouseLinkedList<House>();

        // Adding 3 houses to the linked list
        houseList.AddHouse(1, "11 Street", "Style1");
        houseList.AddHouse(2, "22 Avenue", "Style2");
        houseList.AddHouse(3, "33 Boulevard", "Style3");

        Console.WriteLine("Houses in the list:");
        houseList.DisplayHouses();

        Console.WriteLine("\nEnter a house number to search:");
        int searchNumber = Convert.ToInt32(Console.ReadLine());
        houseList.SearchHouse(searchNumber);
    }
}

