using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using PathFinder;

namespace Kata
{
    public class Kata
    {
        public class Point
        {
            public int X {  get; set; }
            public int Y { get; set; }
            public int Weight { get; set; }
        }
        public static List<Point> AddNeighbors(Point point, int[][] arr, bool[][] visited)
        {
            List<Point> result = new List<Point>();
            int x = point.X;
            int y = point.Y;
            int weight = point.Weight;
            int x1 = x;
            int y1 = y - 1;
            if (y1 >= 0)
            {
                if (!visited[x1][y1] && arr[x1][y1] == 0)
                {
                    result.Add(new Point { X = x1, Y = y1, Weight = weight + 1});
                    arr[x1][y1] = weight + 1;
                }
                    
            }

            x1 = x;
            y1 = y + 1;
            if (y1 < arr.Length)
            {
                if (!visited[x1][y1] && arr[x1][y1] == 0)
                {
                    result.Add(new Point { X = x1, Y = y1, Weight = weight + 1 });
                    arr[x1][y1] = weight + 1;
                }
            }


            x1 = x + 1;
            y1 = y;
            if (x1 < arr.Length)
            {
                if (!visited[x1][y1] && arr[x1][y1] == 0)
                {
                    result.Add(new Point { X = x1, Y = y1, Weight = weight + 1 });
                    arr[x1][y1] = weight + 1;
                }
            }

            x1 = x - 1;
            y1 = y;
            if (x1 >= 0)
            {
                if (!visited[x1][y1] && arr[x1][y1] == 0)
                {
                    result.Add(new Point { X = x1, Y = y1, Weight = weight + 1 });
                    arr[x1][y1] = weight + 1;
                }
            }
                                   
            
            return result;
        }
                
        public static int PathFinder(string maze)
        {
            int result = -1;
            if (string.IsNullOrEmpty(maze)) return result;
            Queue<Point> queue = new Queue<Point>();
            var arr = maze.Split('\n').Select(a=>a.ToCharArray().Select(x=> x == '.' ? 0 : -1).ToArray()).ToArray();
            bool[][] visited = new bool[arr.Length][];
            for (var i = 0; i < arr.Length; i++)
            {
                visited[i] = new bool[arr.Length];
            }
            for (var i = 0; i < arr.Length; i++)
            {
               for (var j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] == 1) visited[i][j] = true;
                    //Console.WriteLine($"i = {i} j = {j} | value = {arr[i][j]}  visited[i][j] = {visited[i][j]}");
                }
            }
            foreach (var p in arr)
            {
                Console.WriteLine($"p = {string.Join(", ", p)}");
            }
                        
            visited[0][0] = true;
            Point point = new Point {X = 0, Y = 0, Weight = 0};
            //foreach(var p in PathFinder(arr, visited, x, y))
            foreach (var p in AddNeighbors(point, arr, visited))
            {
                visited[p.X][p.Y] = true;
                arr[p.X][p.Y] += 1;
                queue.Enqueue(p);
            }
            if (arr.Length == 1)
            {
                result = 0;
            }
            while (queue.Count > 0)
            {
                var param = queue.Dequeue();
                visited[param.X][param.Y] = true;
                Console.WriteLine($"current param  x = {param.X} y = {param.Y} value = {param.Weight}");
                if (param.X == arr.Length - 1 && param.Y == arr.Length - 1)
                {
                    //find
                    Console.WriteLine($"FIND!!!");
                    result = param.Weight;
                    break;
                }
                foreach (var p in AddNeighbors(param, arr, visited))
                {
                    Console.WriteLine($"ADD param  x = {p.X} y = {p.Y}");
                    queue.Enqueue(p);
                }
            }
            Console.WriteLine($"result = {result}");
            return result;
        }

    }

    public partial class Program
    {

        static void Main(string[] args)
        {
            string maze = 
                   ".W.\n" +
                   ".W.\n" +
                   "...";
            Kata.PathFinder( maze );


            maze =  "....\n" +
                    "....\n" +
                    "....\n" +
                    "...."; 
            Kata.PathFinder(maze);

            maze = "......\n" +
                    "......\n" +
                    "......\n" +
                    "......\n" +
                    "......\n" +
                    "......";
            Kata.PathFinder(maze);

            maze = "......\n" +
                    "......\n" +
                    "......\n" +
                    "......\n" +
                    ".....W\n" +
                    "....W.";
            Kata.PathFinder(maze);

            maze = ".";
            Kata.PathFinder(maze);


            maze =  "...W..\n" +
                    ".W.W..\n" +
                    ".W....\n" +
                    ".W.WW.\n" +
                    "...WW.\n" +
                    "...W..";
            Kata.PathFinder(maze);

            maze =  ".W.\n" +
                    "W..\n" +
                    "...";
            Kata.PathFinder(maze);
            maze =  "..W\n" +
                    ".W.\n" +
                    "W..";
            Kata.PathFinder(maze);

            maze =  ".....W\n" +
                    ".WWW.W\n" +
                    ".....W\n" +
                    ".WWWWW\n" +
                    "......\n" +
                    "......";
            Kata.PathFinder(maze);

            maze =  ".....W..\n" +
                    "........\n" +
                    ".......W\n" +
                    "W.WW.WW.\n" +
                    "WWW.....\n" +
                    "..WW..W.\n" +
                    "...W.WW.\n" +
                    "..WW....";
            Kata.PathFinder(maze);

            maze =
                ".W...W...W...\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                ".W.W.W.W.W.W.\n" +
                "...W...W...W.";

            Kata.PathFinder(maze);

        }
    }
}
