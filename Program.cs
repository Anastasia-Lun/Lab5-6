using System;
using System.Collections.Generic;
using System.Diagnostics;

class TreeNode
{
    public int Value;
    public TreeNode Left;
    public TreeNode Right;

    public TreeNode(int value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

class BinarySearchTree
{
    private TreeNode root;

    public void Insert(int value)
    {
        root = InsertRecursive(root, value);
    }

    private TreeNode InsertRecursive(TreeNode node, int value)
    {
        if (node == null)
            return new TreeNode(value);

        if (value < node.Value)
            node.Left = InsertRecursive(node.Left, value);
        else if (value > node.Value)
            node.Right = InsertRecursive(node.Right, value);

        return node;
    }

    public bool Search(int value)
    {
        TreeNode current = root;

        while (current != null)
        {
            if (current.Value == value)
                return true;

            if (value < current.Value)
                current = current.Left;
            else
                current = current.Right;
        }

        return false;
    }

    public int CountNodes()
    {
        return CountNodesRecursive(root);
    }

    private int CountNodesRecursive(TreeNode node)
    {
        if (node == null)
            return 0;

        return 1 +
               CountNodesRecursive(node.Left) +
               CountNodesRecursive(node.Right);
    }

    public int Height()
    {
        return HeightRecursive(root);
    }

    private int HeightRecursive(TreeNode node)
    {
        if (node == null)
            return 0;

        int leftHeight = HeightRecursive(node.Left);
        int rightHeight = HeightRecursive(node.Right);

        return Math.Max(leftHeight, rightHeight) + 1;
    }

    public int CountEvenValues()
    {
        return CountEvenRecursive(root);
    }

    private int CountEvenRecursive(TreeNode node)
    {
        if (node == null)
            return 0;

        int count = 0;

        if (node.Value % 2 == 0)
            count++;

        return count +
               CountEvenRecursive(node.Left) +
               CountEvenRecursive(node.Right);
    }

    public void PreOrder()
    {
        PreOrderRecursive(root);
        Console.WriteLine();
    }

    private void PreOrderRecursive(TreeNode node)
    {
        if (node == null)
            return;

        Console.Write(node.Value + " ");

        PreOrderRecursive(node.Left);
        PreOrderRecursive(node.Right);
    }

    public void InOrder()
    {
        InOrderRecursive(root);
        Console.WriteLine();
    }

    private void InOrderRecursive(TreeNode node)
    {
        if (node == null)
            return;

        InOrderRecursive(node.Left);

        Console.Write(node.Value + " ");

        InOrderRecursive(node.Right);
    }

    public void PostOrder()
    {
        PostOrderRecursive(root);
        Console.WriteLine();
    }

    private void PostOrderRecursive(TreeNode node)
    {
        if (node == null)
            return;

        PostOrderRecursive(node.Left);
        PostOrderRecursive(node.Right);

        Console.Write(node.Value + " ");
    }

    public void BreadthFirstTraversal()
    {
        if (root == null)
        {
            Console.WriteLine("Дерево порожнє");
            return;
        }

        Queue<TreeNode> queue = new Queue<TreeNode>();

        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            TreeNode current = queue.Dequeue();

            Console.Write(current.Value + " ");

            if (current.Left != null)
                queue.Enqueue(current.Left);

            if (current.Right != null)
                queue.Enqueue(current.Right);
        }

        Console.WriteLine();
    }
}
class Graph
{
    private Dictionary<int, List<int>> adjacencyList;

    public Graph()
    {
        adjacencyList = new Dictionary<int, List<int>>();
    }

    public void AddVertex(int vertex)
    {
        if (!adjacencyList.ContainsKey(vertex))
            adjacencyList[vertex] = new List<int>();
    }

    public void AddEdge(int vertex1, int vertex2)
    {
        AddVertex(vertex1);
        AddVertex(vertex2);

        adjacencyList[vertex1].Add(vertex2);
        adjacencyList[vertex2].Add(vertex1);
    }

    public void PrintAdjacencyList()
    {
        foreach (var vertex in adjacencyList)
        {
            Console.Write(vertex.Key + ": ");

            foreach (int neighbor in vertex.Value)
                Console.Write(neighbor + " ");

            Console.WriteLine();
        }
    }

    public List<int> BFS(int startVertex)
    {
        List<int> result = new List<int>();

        if (!adjacencyList.ContainsKey(startVertex))
            return result;

        HashSet<int> visited = new HashSet<int>();
        Queue<int> queue = new Queue<int>();

        visited.Add(startVertex);
        queue.Enqueue(startVertex);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            result.Add(current);

            foreach (int neighbor in adjacencyList[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }

        return result;
    }

    public List<int> DFS(int startVertex)
    {
        List<int> result = new List<int>();
        HashSet<int> visited = new HashSet<int>();

        DFSRecursive(startVertex, visited, result);

        return result;
    }

    private void DFSRecursive(
        int vertex,
        HashSet<int> visited,
        List<int> result)
    {
        if (!adjacencyList.ContainsKey(vertex))
            return;

        if (visited.Contains(vertex))
            return;

        visited.Add(vertex);

        result.Add(vertex);

        foreach (int neighbor in adjacencyList[vertex])
            DFSRecursive(neighbor, visited, result);
    }

    public bool HasPath(int startVertex, int endVertex)
    {
        List<int> visitedVertices = BFS(startVertex);

        foreach (int vertex in visitedVertices)
        {
            if (vertex == endVertex)
                return true;
        }

        return false;
    }

    public void PrintIsolatedVertices()
    {
        Console.Write("Ізольовані вершини: ");

        bool found = false;

        foreach (var vertex in adjacencyList)
        {
            if (vertex.Value.Count == 0)
            {
                Console.Write(vertex.Key + " ");
                found = true;
            }
        }

        if (!found)
            Console.Write("немає");

        Console.WriteLine();
    }

    public int EdgeCount()
    {
        int count = 0;

        foreach (var vertex in adjacencyList)
            count += vertex.Value.Count;

        return count / 2;
    }
}
class Program
{
    static Random random = new Random();

    static void Main()
    {
        Console.WriteLine("БІНАРНЕ ДЕРЕВО");

        BinarySearchTree tree = new BinarySearchTree();

        int[] values = { 50, 30, 70, 20, 40, 60, 80, 10, 90 };

        foreach (int value in values)
            tree.Insert(value);

        Console.Write("Прямий обхід: ");
        tree.PreOrder();

        Console.Write("Симетричний обхід: ");
        tree.InOrder();

        Console.Write("Зворотний обхід: ");
        tree.PostOrder();

        Console.Write("Обхід у ширину: ");
        tree.BreadthFirstTraversal();

        Console.WriteLine("Кількість вузлів: " + tree.CountNodes());

        Console.WriteLine("Висота дерева: " + tree.Height());

        Console.WriteLine("Пошук 60: " +
            (tree.Search(60) ? "знайдено" : "не знайдено"));

        Console.WriteLine("Пошук 999: " +
            (tree.Search(999) ? "знайдено" : "не знайдено"));

        Console.WriteLine("Кількість парних значень (варіант 5): " +
            tree.CountEvenValues());

        TreeExperiment();

        Console.WriteLine();
        Console.WriteLine("ГРАФ");

        Graph graph = new Graph();

        graph.AddEdge(1, 2);
        graph.AddEdge(1, 3);
        graph.AddEdge(2, 4);
        graph.AddEdge(3, 5);
        graph.AddEdge(5, 6);

        graph.AddVertex(7);

        Console.WriteLine("Список суміжності:");

        graph.PrintAdjacencyList();

        Console.WriteLine("BFS: " +
            string.Join(" ", graph.BFS(1)));

        Console.WriteLine("DFS: " +
            string.Join(" ", graph.DFS(1)));

        Console.WriteLine("Шлях між 1 і 6: " +
            (graph.HasPath(1, 6) ? "є" : "немає"));

        Console.WriteLine("Шлях між 1 і 7: " +
            (graph.HasPath(1, 7) ? "є" : "немає"));

        graph.PrintIsolatedVertices();

        GraphExperiment();
    }

    static void TreeExperiment()
    {
        Console.WriteLine();
        Console.WriteLine("ЕКСПЕРИМЕНТ ДЛЯ ДЕРЕВА");
        Console.WriteLine();

        int[] sizes = { 100, 1000, 5000 };

        foreach (int size in sizes)
        {
            double bstInsertTime = 0;
            double bstSearchTime = 0;

            double setInsertTime = 0;
            double setSearchTime = 0;

            for (int run = 0; run < 3; run++)
            {
                List<int> numbers = new List<int>();

                for (int i = 0; i < size; i++)
                    numbers.Add(random.Next(1, 100000));

                Stopwatch stopwatch = new Stopwatch();

                BinarySearchTree tree = new BinarySearchTree();

                stopwatch.Start();

                foreach (int number in numbers)
                    tree.Insert(number);

                stopwatch.Stop();

                bstInsertTime += stopwatch.Elapsed.TotalMilliseconds;

                stopwatch.Restart();

                foreach (int number in numbers)
                    tree.Search(number);

                stopwatch.Stop();

                bstSearchTime += stopwatch.Elapsed.TotalMilliseconds;

                SortedSet<int> set = new SortedSet<int>();

                stopwatch.Restart();

                foreach (int number in numbers)
                    set.Add(number);

                stopwatch.Stop();

                setInsertTime += stopwatch.Elapsed.TotalMilliseconds;

                stopwatch.Restart();

                foreach (int number in numbers)
                    set.Contains(number);

                stopwatch.Stop();

                setSearchTime += stopwatch.Elapsed.TotalMilliseconds;
            }

            Console.WriteLine("Розмір даних: " + size);
            Console.WriteLine();

            Console.WriteLine("BST");
            Console.WriteLine("Вставка: " +
                (bstInsertTime / 3).ToString("F3") + " мс");

            Console.WriteLine("Пошук: " +
                (bstSearchTime / 3).ToString("F3") + " мс");

            Console.WriteLine();

            Console.WriteLine("SortedSet");

            Console.WriteLine("Вставка: " +
                (setInsertTime / 3).ToString("F3") + " мс");

            Console.WriteLine("Пошук: " +
                (setSearchTime / 3).ToString("F3") + " мс");
        }
    }

    static void GraphExperiment()
    {
        Console.WriteLine();
        Console.WriteLine("ЕКСПЕРИМЕНТ ДЛЯ ГРАФА");
        Console.WriteLine();

        int[] sizes = { 10, 50, 100 };

        foreach (int size in sizes)
        {
            double bfsTime = 0;
            double dfsTime = 0;

            for (int run = 0; run < 3; run++)
            {
                Graph graph = new Graph();

                for (int i = 1; i <= size; i++)
                    graph.AddVertex(i);

                for (int i = 1; i < size; i++)
                    graph.AddEdge(i, i + 1);

                Stopwatch stopwatch = new Stopwatch();

                stopwatch.Start();

                graph.BFS(1);

                stopwatch.Stop();

                bfsTime += stopwatch.Elapsed.TotalMilliseconds;

                stopwatch.Restart();

                graph.DFS(1);

                stopwatch.Stop();

                dfsTime += stopwatch.Elapsed.TotalMilliseconds;
            }

            Console.WriteLine("Кількість вершин: " + size);

            Console.WriteLine("Кількість ребер: " +
                (size - 1));

            Console.WriteLine("Стартова вершина: 1");

            Console.WriteLine("Середній час BFS: " +
                (bfsTime / 3).ToString("F3") + " мс");

            Console.WriteLine("Середній час DFS: " +
                (dfsTime / 3).ToString("F3") + " мс");
        }
    }
}