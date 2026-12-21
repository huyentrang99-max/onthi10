using System;
using System.Collections.Generic;

namespace Question2_Matrix_DFS_Dijkstra
{
    internal class Program
    {
        static int n;
        static int[,] adj;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Nhap so dinh n va so canh m:");
            string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            n = int.Parse(input[0]);
            int m = int.Parse(input[1]);

            adj = new int[n + 1, n + 1]; // Đỉnh từ 1 đến n

            Console.WriteLine("Nhap m canh theo dang: u v w (1 <= u, v <= n)");
            for (int i = 0; i < m; i++)
            {
                input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int u = int.Parse(input[0]);
                int v = int.Parse(input[1]);
                int w = int.Parse(input[2]);

                adj[u, v] = w;
                adj[v, u] = w; // Đồ thị vô hướng
            }

            Console.Write("Nhap dinh bat dau s: ");
            int s = int.Parse(Console.ReadLine());

            if (s < 1 || s > n)
            {
                Console.WriteLine("Dinh bat dau khong hop le.");
                return;
            }

            Console.WriteLine();
            DFS(s);
            Console.WriteLine();
            Dijkstra(s);
        }

        // c. Duyệt theo chiều sâu (DFS)
        static void DFS(int start)
        {
            bool[] visited = new bool[n + 1];
            Console.Write("Thu tu DFS: ");
            DFS_Rec(start, visited);
            Console.WriteLine();
        }

        static void DFS_Rec(int u, bool[] visited)
        {
            visited[u] = true;
            Console.Write(u + " ");

            for (int v = 1; v <= n; v++)
            {
                if (adj[u, v] != 0 && !visited[v])
                    DFS_Rec(v, visited);
            }
        }

        // d. Thuật toán Dijkstra
        static void Dijkstra(int s)
        {
            int[] dist = new int[n + 1];
            int[] trace = new int[n + 1];
            bool[] visited = new bool[n + 1];

            for (int i = 1; i <= n; i++)
            {
                dist[i] = int.MaxValue;
                trace[i] = -1;
                visited[i] = false;
            }

            dist[s] = 0;
            int dem = 0;

            while (dem < n)
            {
                int u = -1;
                for (int i = 1; i <= n; i++)
                {
                    if (!visited[i] && (u == -1 || dist[i] < dist[u]))
                        u = i;
                }

                if (u == -1 || dist[u] == int.MaxValue)
                    break;

                visited[u] = true;
                dem++;

                for (int v = 1; v <= n; v++)
                {
                    if (!visited[v] && adj[u, v] != 0 && dist[v] > dist[u] + adj[u, v])
                    {
                        dist[v] = dist[u] + adj[u, v];
                        trace[v] = u;
                    }
                }
            }

            Console.WriteLine("Ket qua Dijkstra tu dinh " + s + ":");
            for (int i = 1; i <= n; i++)
            {
                if (dist[i] == int.MaxValue)
                    Console.WriteLine($"Distance from {s} to {i}: Infinity");
                else
                    Console.WriteLine($"Distance from {s} to {i}: {dist[i]} (Path: {BuildPath(i, trace)})");
            }
        }

        static string BuildPath(int t, int[] trace)
        {
            List<int> path = new List<int>();
            for (int cur = t; cur != -1; cur = trace[cur])
                path.Add(cur);
            path.Reverse();
            return string.Join(" -> ", path);
        }
    }
}
//6 8
//1 2 5
//1 3 6
//2 3 1
//2 4 3
//2 5 4
//3 4 2
//4 5 7
//5 6 2
//1
