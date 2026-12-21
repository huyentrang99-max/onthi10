using System;

namespace De2_Question1_MusicPlayer
{
    // Node cho danh sách liên kết đôi
    public class SongNode
    {
        public string Name;
        public SongNode Prev;
        public SongNode Next;

        public SongNode(string name)
        {
            Name = name;
            Prev = null;
            Next = null;
        }
    }

    public class MusicPlayer
    {
        private SongNode head;
        private SongNode tail;
        private SongNode current;

        // ADD <song name>: Thêm bài hát vào cuối danh sách
        public void Add(string name)
        {
            SongNode newNode = new SongNode(name);
            if (head == null)
            {
                head = tail = current = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        // NEXT: Chuyển sang bài kế tiếp
        public void Next()
        {
            if (current != null && current.Next != null)
                current = current.Next;
        }

        // BACK: Quay lại bài trước đó
        public void Back()
        {
            if (current != null && current.Prev != null)
                current = current.Prev;
        }

        // SHOW: In toàn bộ danh sách bài hát
        public void Show()
        {
            if (head == null)
            {
                Console.WriteLine("Danh sach rong");
                return;
            }

            SongNode temp = head;
            while (temp != null)
            {
                Console.Write(temp.Name);
                if (temp.Next != null)
                    Console.Write(" -> ");
                temp = temp.Next;
            }
            Console.WriteLine();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MusicPlayer player = new MusicPlayer();

            Console.WriteLine("Nhap lenh (ADD <ten>, NEXT, BACK, SHOW). Enter dong trong de dung:");

            while (true)
            {
                string line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    break;

                string[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string cmd = parts[0].ToUpper();

                if (cmd == "ADD" && parts.Length >= 2)
                    player.Add(parts[1]);
                else if (cmd == "NEXT")
                    player.Next();
                else if (cmd == "BACK")
                    player.Back();
                else if (cmd == "SHOW")
                    player.Show();
            }
        }
    }
}
