using NUnit.Framework;
using RobotCleaner;

namespace RobotCleanerTests
{
    [TestFixture]
    public class RobotCleanerTests
    {
        [Test]
        public void Map_InitializesCorrectly()
        {
            Map map = new Map(5, 5);
            Assert.AreEqual(5, map.Width);
            Assert.AreEqual(5, map.Height);
            Assert.IsFalse(map.HasDirt());
        }

        [Test]
        public void Map_AddDirtAndObstacle_WorksCorrectly()
        {
            Map map = new Map(5, 5);
            map.AddDirt(2, 2);
            map.AddObstacle(1, 1);

            Assert.IsTrue(map.IsDirt(2, 2));
            Assert.IsTrue(map.IsObstacle(1, 1));
            Assert.IsFalse(map.IsObstacle(0, 0));
        }

        [Test]
        public void Map_Clean_RemovesDirt()
        {
            Map map = new Map(5, 5);
            map.AddDirt(2, 2);
            Assert.IsTrue(map.HasDirt());

            map.Clean(2, 2);
            Assert.IsFalse(map.HasDirt());
        }

        [Test]
        public void Robot_MoveTo_WorksWhenNotBlocked()
        {
            Map map = new Map(5, 5);
            IStrategy strategy = new SpiralStrategy();
            Robot robot = new Robot(map, strategy);

            bool moved = robot.MoveTo(2, 2);
            Assert.IsTrue(moved);
            Assert.AreEqual(2, robot.X);
            Assert.AreEqual(2, robot.Y);
        }

        [Test]
        public void Robot_MoveTo_FailsWhenBlocked()
        {
            Map map = new Map(5, 5);
            map.AddObstacle(1, 1);
            IStrategy strategy = new SpiralStrategy();
            Robot robot = new Robot(map, strategy);

            bool moved = robot.MoveTo(1, 1);
            Assert.IsFalse(moved);
        }

        [Test]
        public void Robot_CleanCurrentSpot_RemovesDirt()
        {
            Map map = new Map(5, 5);
            map.AddDirt(2, 2);
            IStrategy strategy = new SpiralStrategy();
            Robot robot = new Robot(map, strategy);
            robot.MoveTo(2, 2);

            robot.CleanCurrentSpot();

            Assert.IsFalse(map.HasDirt());
        }

        [Test]
        public void SpiralStrategy_CleansAllDirt()
        {
            Map map = new Map(7, 7);
            map.AddDirt(1, 1);
            map.AddDirt(3, 3);
            map.AddDirt(5, 5);
            map.AddObstacle(2, 2);

            IStrategy strategy = new SpiralStrategy();
            Robot robot = new Robot(map, strategy);
            robot.StartCleaning();

            Assert.IsFalse(map.HasDirt());
        }

        [Test]
        public void SpiralStrategy_SkipsObstacles()
        {
            Map map = new Map(7, 7);
            map.AddDirt(3, 3);
            map.AddObstacle(3, 2);
            map.AddObstacle(2, 3);

            IStrategy strategy = new SpiralStrategy();
            Robot robot = new Robot(map, strategy);
            robot.StartCleaning();

            Assert.IsFalse(map.HasDirt());
        }
    }
}
