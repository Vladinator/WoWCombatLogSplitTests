using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class SettingsTests
    {
        private static readonly string FilePath = "TestFile.txt";
        private static readonly string DirPath = "TestDir";
        private static readonly double Gap = 2.0;
        private static readonly string FilePathFull = Path.Combine(AppContext.BaseDirectory, FilePath);
        private static readonly string DirPathFull = Path.Combine(AppContext.BaseDirectory, DirPath);
        private static Settings Create()
        {
            Settings settings = new([]);
            settings.TrySetFile(FilePath);
            settings.TrySetDir(DirPath);
            settings.TrySetGap(Gap);
            return settings;
        }
        [TestMethod]
        public void TrySetFile()
        {
            Settings settings = Create();
            Assert.AreEqual(FilePath, settings.FilePath);
            settings.TrySetFile(null);
            Assert.AreEqual(FilePath, settings.FilePath);
            settings.TrySetFile("");
            Assert.AreEqual(FilePath, settings.FilePath);
            settings.TrySetFile(".");
            Assert.AreEqual(".", settings.FilePath);
            settings.TrySetFile(FilePath);
            Assert.AreEqual(FilePath, settings.FilePath);
            Assert.AreEqual(FilePathFull, settings.FilePathFull);
        }
        [TestMethod]
        public void TrySetDir()
        {
            Settings settings = Create();
            Assert.AreEqual(DirPath, settings.DirPath);
            settings.TrySetDir(null);
            Assert.AreEqual(DirPath, settings.DirPath);
            settings.TrySetDir("");
            Assert.AreEqual(DirPath, settings.DirPath);
            settings.TrySetDir(".");
            Assert.AreEqual(".", settings.DirPath);
            settings.TrySetDir(DirPath);
            Assert.AreEqual(DirPath, settings.DirPath);
            Assert.AreEqual(DirPathFull, settings.DirPathFull);
        }
        [TestMethod]
        public void TrySetGap()
        {
            Settings settings = Create();
            Assert.AreEqual(Gap, settings.Gap);
            settings.TrySetGap(null);
            Assert.AreEqual(Gap, settings.Gap);
            settings.TrySetGap("");
            Assert.AreEqual(Gap, settings.Gap);
            settings.TrySetGap(".");
            Assert.AreEqual(Gap, settings.Gap);
            settings.TrySetGap("1.5");
            Assert.AreEqual(1.5, settings.Gap);
            settings.TrySetGap(2.5);
            Assert.AreEqual(2.5, settings.Gap);
            settings.TrySetGap(3);
            Assert.AreEqual(3, settings.Gap);
            settings.TrySetGap(4L);
            Assert.AreEqual(4, settings.Gap);
            settings.TrySetGap(4.5F);
            Assert.AreEqual(4.5, settings.Gap);
        }
    }
}
