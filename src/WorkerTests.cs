using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class WorkerTests
    {
        private readonly Settings Settings = new([]);
        [TestInitialize]
        public void TestInitialize()
        {
            Settings.TrySetFile(Path.GetTempFileName());
            Settings.TrySetDir(Path.GetTempPath());
            Settings.TrySetGap(1);
            File.WriteAllLines(Settings.FilePathFull, [
                "1/1/2025 01:00:00.0000  EOL",
                "1/1/2025 02:00:00.0000  EOL",
                "1/1/2025 03:00:00.0000  EOL",
            ]);
        }
        [TestCleanup]
        public void TestCleanup()
        {
            File.Delete(Settings.FilePathFull);
        }
        [TestMethod]
        public void NoGaps()
        {
            Settings.TrySetGap(2);
            Console.WriteLine(Settings.FilePathFull);
            var worker = new Worker(Settings);
            var success = worker.Process((group, filePath, exists) =>
            {
                File.Delete(filePath);
                Assert.Fail();
            });
            Assert.IsFalse(success);
        }
        [TestMethod]
        public void Gaps()
        {
            Settings.TrySetGap(0.5);
            var worker = new Worker(Settings);
            var success = worker.Process((group, filePath, exists) =>
            {
                File.Delete(filePath);
                Assert.IsGreaterThan(0, filePath.Length);
                Assert.IsFalse(exists);
            });
            Assert.IsTrue(success);
        }
    }
}
