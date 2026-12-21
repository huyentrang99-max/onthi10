using System;

namespace Question1_TrainStation
{
    public class Node
    {
        public string TrainName;
        public Node Next;

        public Node(string trainName)
        {
            TrainName = trainName;
            Next = null;
        }
    }

    public class TrainStack
    {
        private Node top;

        public TrainStack()
        {
            top = null;
        }

        // ADD <train name>: Đưa tàu vào đầu ga
        public void Add(string trainName)
        {
            Node newNode = new Node(trainName);
            newNode.Next = top;
            top = newNode;
        }

        // REMOVE: Cho tàu ở đầu ga rời đi
        public void Remove()
        {
            if (top == null)
                return;
            top = top.Next;
        }

        // STATUS: In danh sách tàu theo thứ tự từ đầu ga vào trong
        public void Status()
        {
            if (top == null)
            {
                Console.WriteLine("Ga rong");
                return;
            }

            Node current = top;
            while (current != null)
            {
                Console.Write(current.TrainName);
                if (current.Next != null)
                    Console.Write(" -> ");
                current = current.Next;
            }
            Console.WriteLine();
        }

        // FIND <train name>: Kiểm tra tàu có trong ga hay không
        public bool Find(string trainName)
        {
            Node current = top;
            while (current != null)
            {
                if (current.TrainName == trainName)
                    return true;
                current = current.Next;
            }
            return false;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            TrainStack station = new TrainStack();

            Console.WriteLine("Nhap lenh (ADD <ten>, REMOVE, STATUS, FIND <ten>). Enter dong trong de dung:");

            while (true)
            {
                string line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    break;

                string[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string cmd = parts[0].ToUpper();

                if (cmd == "ADD" && parts.Length >= 2)
                    station.Add(parts[1]);
                else if (cmd == "REMOVE")
                    station.Remove();
                else if (cmd == "STATUS")
                    station.Status();
                else if (cmd == "FIND" && parts.Length >= 2)
                    Console.WriteLine(station.Find(parts[1]) ? "YES" : "NO");
            }
        }
    }
}
//ADD trainA
//ADD trainB
//ADD trainC
//REMOVE
//STATUS
//ADD trainD
//STATUS
//FIND trainC
