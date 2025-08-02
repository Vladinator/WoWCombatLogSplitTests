using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class LogReaderTests
    {
        private readonly Settings Settings = new([]);
        private readonly string[] Lines = [
            "1/1/2025 01:00:00.0000  EOL",
            "1/1/2025 02:00:00.0000  EOL",
            "1/1/2025 03:00:00.0000  EOL",
        ];
        [TestInitialize]
        public void TestInitialize()
        {
            Settings.TrySetFile(Path.GetTempFileName());
            Settings.TrySetDir(Path.GetTempPath());
            Settings.TrySetGap(1);
            File.WriteAllLines(Settings.FilePathFull, Lines);
        }
        [TestCleanup]
        public void TestCleanup()
        {
            File.Delete(Settings.FilePathFull);
        }
        [TestMethod]
        public void ProcessFile()
        {
            var logReader = new LogReader(Settings.FilePath, Settings.Gap);
            Assert.IsFalse(logReader.IsProcessed);
            Assert.AreEqual(0, logReader.FileLength);
            Assert.IsEmpty(logReader.Lines);
            logReader.Process();
            Assert.IsTrue(logReader.IsProcessed);
            Assert.IsGreaterThan(0, logReader.FileLength);
            Assert.HasCount(Lines.Length, logReader.Lines);
        }
        [TestMethod]
        public void ProcessLines()
        {
            var logReader = new LogReader(Settings.FilePath, Settings.Gap);
            logReader.Process();
            long prevPosition = -1;
            DateTime prevStartTimestamp = DateTime.MinValue;
            DateTime prevEndTimestamp = DateTime.MinValue;
            foreach (var line in logReader.Lines)
            {
                Assert.IsGreaterThan(prevPosition, line.Position);
                prevPosition = line.Position;
                Assert.IsGreaterThanOrEqualTo(prevStartTimestamp, line.StartTimestamp);
                prevStartTimestamp = line.StartTimestamp;
                Assert.IsGreaterThanOrEqualTo(prevEndTimestamp, line.EndTimestamp);
                prevEndTimestamp = line.StartTimestamp;
                Assert.IsGreaterThanOrEqualTo(prevEndTimestamp, prevStartTimestamp);
            }
        }
    }
}
