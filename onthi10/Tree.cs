using System;

namespace De2_Question2_BST
{
    public class Node
    {
        public int Value;
        public Node Left;
        public Node Right;

        public Node(int value)
        {
            Value = value;
            Left = Right = null;
        }
    }

    public class BinarySearchTree
    {
        public Node Root;

        // b. Thêm một giá trị vào BST
        public void Insert(int value)
        {
            Root = InsertRec(Root, value);
        }

        private Node InsertRec(Node root, int value)
        {
            if (root == null)
                return new Node(value);

            if (value < root.Value)
                root.Left = InsertRec(root.Left, value);
            else if (value > root.Value)
                root.Right = InsertRec(root.Right, value);

            return root;
        }

        // c. Duyệt cây theo thứ tự trước (Pre-order: Node -> Left -> Right)
        public void Preorder()
        {
            PreorderRec(Root);
            Console.WriteLine();
        }

        private void PreorderRec(Node root)
        {
            if (root == null)
                return;

            Console.Write(root.Value + " ");
            PreorderRec(root.Left);
            PreorderRec(root.Right);
        }

        // d. Tìm kiếm giá trị x trong BST
        public bool Search(int value)
        {
            return SearchRec(Root, value);
        }

        private bool SearchRec(Node root, int value)
        {
            if (root == null)
                return false;
            if (root.Value == value)
                return true;

            if (value < root.Value)
                return SearchRec(root.Left, value);
            else
                return SearchRec(root.Right, value);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            BinarySearchTree bst = new BinarySearchTree();

            // a. Nhập danh sách các số nguyên khác nhau
            Console.WriteLine("Nhap day so nguyen (cach nhau boi dau cach):");
            string line = Console.ReadLine();
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string p in parts)
            {
                bst.Insert(int.Parse(p));
            }

            // c. Duyệt Pre-order
            Console.Write("Duyet truoc (Pre-order): ");
            bst.Preorder();

            // d. Nhập x và kiểm tra tồn tại
            Console.Write("Nhap so x can tim: ");
            int x = int.Parse(Console.ReadLine());

            if (bst.Search(x))
                Console.WriteLine($"So {x} CO ton tai trong cay BST.");
            else
                Console.WriteLine($"So {x} KHONG ton tai trong cay BST.");
        }
    }
}
//8 3 10 1 6 14 4 7 13
//6
