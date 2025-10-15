using System;
using NUnit.Framework;
using RobotCleaner;

namespace RobotCleaner.Tests
{
    [TestFixture]
    public class PerimeterHuggerStrategyTests
    {
        [Test]
        public void Robot_Cleans_Perimeter_Without_Obstacles()
        {

            var map = new Map(5, 5);
            var strategy = new PerimeterHuggerStrategy();
            var robot = new Robot(map, strategy);


            robot.StartCleaning();

    
            for (int x = 0; x < map.Width; x++)
            {
                Assert.That(IsCleaned(map, x, 0), $"Top edge not cleaned at ({x},0)");
                Assert.That(IsCleaned(map, x, map.Height - 1), $"Bottom edge not cleaned at ({x},{map.Height - 1})");
            }
            for (int y = 0; y < map.Height; y++)
            {
                Assert.That(IsCleaned(map, 0, y), $"Left edge not cleaned at (0,{y})");
                Assert.That(IsCleaned(map, map.Width - 1, y), $"Right edge not cleaned at ({map.Width - 1},{y})");
            }
        }

        [Test]
        public void Robot_Stops_At_Obstacles_On_Perimeter()
        {
            // Arrange
            var map = new Map(5, 5);
            map.AddObstacle(2, 0);  
            var strategy = new PerimeterHuggerStrategy();
            var robot = new Robot(map, strategy);

            // Act
            robot.StartCleaning();

      

            Assert.That(!IsCleaned(map, 2, 0), "Obstacle should not be cleaned");


            Assert.That(IsCleaned(map, 0, 0));
            Assert.That(IsCleaned(map, 1, 0));
        }

        [Test]
        public void Robot_Does_Not_Move_Out_Of_Bounds()
        {
            // Arrange
            var map = new Map(3, 3);
            var strategy = new PerimeterHuggerStrategy();
            var robot = new Robot(map, strategy);

            // Act
            robot.StartCleaning();

            // Assert
            Assert.That(robot.X, Is.GreaterThanOrEqualTo(0));
            Assert.That(robot.Y, Is.GreaterThanOrEqualTo(0));
            Assert.That(robot.X, Is.LessThan(map.Width));
            Assert.That(robot.Y, Is.LessThan(map.Height));
        }

        private bool IsCleaned(Map map, int x, int y)
        {
       
            var field = typeof(Map).GetField("_grid", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var grid = (Array)field.GetValue(map);
            var cellValue = grid.GetValue(x, y).ToString();
            return cellValue == "Cleaned";
        }
    }
}
