using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class LogWriterTests
    {
        private readonly Settings Settings = new([]);
        private readonly string[] Lines = [
            "1/1/2025 01:00:00.0000  EOL",
            "1/1/2025 02:00:00.0000  EOL",
            "1/1/2025 03:00:00.0000  EOL",
        ];
        private readonly string FilePath = Path.GetTempFileName();
        private readonly string DirPath = Path.GetTempPath();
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
            File.Delete(FilePath);
        }
        [TestMethod]
        public void Split()
        {
            var logReader = new LogReader(Settings.FilePath, Settings.Gap);
            logReader.Process();
            var groups = LogUtils.GroupLogReader(logReader, logReader.IsClose);
            Assert.IsGreaterThan(1, groups.Length);
            LogWriter logWriter = new(FilePath, DirPath);
            logWriter.Split(groups, (group, filePath, exists) =>
            {
                File.Delete(filePath);
                Assert.IsFalse(exists);
                Assert.IsGreaterThanOrEqualTo(0, group.StartPosition);
                Assert.IsGreaterThan(group.StartPosition, group.EndPosition);
            });
        }
    }
}
