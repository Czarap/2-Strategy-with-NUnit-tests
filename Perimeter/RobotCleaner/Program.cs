using System;
using System.Threading;

namespace RobotCleaner
{
    public class Map
    {
        private enum CellType { Empty, Dirt, Obstacle, Cleaned };
        private CellType[,] _grid;
        public int Width { get; private set; }
        public int Height { get; private set; }

        public Map(int width, int height)
        {
            Width = width;
            Height = height;
            _grid = new CellType[width, height];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    _grid[x, y] = CellType.Empty;
        }

        public bool IsInBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
        public bool IsDirt(int x, int y) => IsInBounds(x, y) && _grid[x, y] == CellType.Dirt;
        public bool IsObstacle(int x, int y) => IsInBounds(x, y) && _grid[x, y] == CellType.Obstacle;

        public void AddObstacle(int x, int y)
        {
            if (IsInBounds(x, y)) _grid[x, y] = CellType.Obstacle;
        }

        public void AddDirt(int x, int y)
        {
            if (IsInBounds(x, y)) _grid[x, y] = CellType.Dirt;
        }

        public void Clean(int x, int y)
        {
            if (IsInBounds(x, y) && _grid[x, y] == CellType.Dirt)
                _grid[x, y] = CellType.Cleaned;
        }

        public void Display(int robotX, int robotY)
        {
            Console.Clear();
            Console.WriteLine("Vacuum cleaner robot simulation");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Legends: #=Obstacle, D=Dirt, R=Robot, C=Cleaned, .=Empty");
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (x == robotX && y == robotY)
                        Console.Write("R ");
                    else
                    {
                        switch (_grid[x, y])
                        {
                            case CellType.Empty: Console.Write(". "); break;
                            case CellType.Dirt: Console.Write("D "); break;
                            case CellType.Obstacle: Console.Write("# "); break;
                            case CellType.Cleaned: Console.Write("C "); break;
                        }
                    }
                }
                Console.WriteLine();
            }
            Thread.Sleep(70);
        }
    }

    public interface IStrategy
    {
        void Clean(Robot robot);
    }

    public class Robot
    {
        private readonly Map _map;
        private readonly IStrategy _strategy;
        public int X { get; set; }
        public int Y { get; set; }
        public Map Map => _map;

        public Robot(Map map, IStrategy strategy)
        {
            _map = map;
            _strategy = strategy;
        }

        public bool MoveTo(int newX, int newY)
        {

            if (_map.IsInBounds(newX, newY))
            {
                X = newX;
                Y = newY;
                _map.Display(X, Y);
                return true;
            }
            return false;
        }

        public void CleanCurrentSpot()
        {
            if (_map.IsDirt(X, Y))
            {
                _map.Clean(X, Y);
                _map.Display(X, Y);
            }
        }

        public void StartCleaning()
        {
            _strategy.Clean(this);
        }
    }

    public class PerimeterHuggerStrategy : IStrategy
    {
        public void Clean(Robot robot)
        {
            robot.X = 0;
            robot.Y = 0;
            robot.Map.Display(robot.X, robot.Y);
            robot.CleanCurrentSpot();

            while (robot.MoveTo(robot.X + 1, robot.Y))
                robot.CleanCurrentSpot();

            while (robot.MoveTo(robot.X, robot.Y + 1))
                robot.CleanCurrentSpot();


            while (robot.MoveTo(robot.X - 1, robot.Y))
                robot.CleanCurrentSpot();

            while (robot.MoveTo(robot.X, robot.Y - 1))
                robot.CleanCurrentSpot();

            robot.Map.Display(robot.X, robot.Y);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Initialize robot");

            Map map = new Map(10, 10);


            map.AddDirt(3, 0);
            map.AddDirt(7, 0);


            map.AddObstacle(5, 0);

            map.AddDirt(9, 4);


            map.AddObstacle(0, 6);


            map.AddDirt(2, 9);
            map.AddDirt(8, 9);

            IStrategy strategy = new PerimeterHuggerStrategy();
            Robot robot = new Robot(map, strategy);
            robot.StartCleaning();

            Console.WriteLine("Cleaning complete!");
        }
    }
}