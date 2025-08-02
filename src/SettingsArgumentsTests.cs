using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class SettingsArgumentsTests
    {
        private static SettingsArguments Create(string[]? args = null)
        {
            args ??= [];
            var settings = new SettingsArguments(args);
            settings.Process();
            return settings;
        }
        [TestMethod]
        public void IsInvalid()
        {
            string[][] dataSet = [
                [],
                [""],
                ["."],
                ["-"],
                ["--"],
                ["/"],
            ];
            foreach (string[] data in dataSet)
            {
                var settings = Create(data);
                Assert.IsFalse(settings.IsValid());
                Assert.AreEqual("", settings.FilePath);
                Assert.AreEqual("", settings.FilePathFull);
                Assert.AreEqual("", settings.DirPath);
                Assert.AreEqual("", settings.DirPathFull);
                Assert.AreEqual(1, settings.Gap);
            }
        }
        [TestMethod]
        public void IsValid()
        {
            var tempFile = Path.GetTempFileName();
            string[][] dataSet = [
                [tempFile],
                ["-f", tempFile],
                ["--f", tempFile],
                ["--file", tempFile],
                ["-d", ".", tempFile],
                ["--d", ".", tempFile],
                ["--dir", ".", tempFile],
                ["-d", ".", "-f", tempFile],
                ["-f", tempFile, "-d", "."],
                ["-g", "1.5", tempFile, "-d", "."],
                ["--g", "1.5", tempFile, "-d", "."],
                ["--gap", "1.5", tempFile, "-d", "."],
            ];
            foreach (var data in dataSet)
            {
                var settings = Create(data);
                Assert.IsTrue(settings.IsValid());
                Assert.AreEqual(tempFile, settings.FilePath);
                Assert.AreEqual(tempFile, settings.FilePathFull);
                var dirIndex = Array.IndexOf(data, "-d");
                if (dirIndex > -1)
                {
                    var dirValue = data[dirIndex + 1];
                    var dirFullValue = Path.GetFullPath(dirValue);
                    Assert.AreEqual(dirValue, settings.DirPath);
                    Assert.AreEqual(dirFullValue, settings.DirPathFull);
                }
                int gapIndex = Array.FindIndex(data, (v) => v.Contains("-g"));
                if (gapIndex > -1)
                {
                    var gapValue = data[gapIndex + 1];
                    Assert.IsTrue(double.TryParse(gapValue, out var gapDouble));
                    Assert.AreEqual(gapDouble, settings.Gap);
                }
            }
            File.Delete(tempFile);
        }
    }
}
