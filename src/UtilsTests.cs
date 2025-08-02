using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class UtilsTests
    {
        [TestMethod]
        public void FileUtilsTests()
        {
            var filePath = Path.GetTempFileName();
            File.WriteAllText(filePath, "");
            var fh = File.OpenHandle(filePath, FileMode.Open, FileAccess.ReadWrite);
            var prevCreated = File.GetCreationTime(fh);
            var prevModified = File.GetLastWriteTime(fh);
            var prevAccessed = File.GetLastAccessTime(fh);
            var created = DateTime.Parse("2020-01-01T13:00:00");
            var modified = DateTime.Parse("2020-01-01T14:00:00");
            Assert.AreNotEqual(prevCreated, created);
            Assert.AreNotEqual(prevModified, modified);
            Assert.AreNotEqual(prevAccessed, modified);
            FileUtils.SetAttributes(fh, created, modified);
            prevCreated = File.GetCreationTime(fh);
            prevModified = File.GetLastWriteTime(fh);
            prevAccessed = File.GetLastAccessTime(fh);
            Assert.AreEqual(prevCreated, created);
            Assert.AreEqual(prevModified, modified);
            Assert.AreEqual(prevAccessed, modified);
            fh.Close();
            File.Delete(filePath);
        }
        [TestMethod]
        public void FormatUtilsTests()
        {
            var dateTime = DateTime.Parse("2020-01-01T13:30:59");
            var dateTimeText = FormatUtils.GetDateTime(dateTime, "yyyy-MM-dd HH:mm:ss");
            Assert.AreEqual("2020-01-01 13:30:59", dateTimeText);
            var dateTimeFuture = dateTime.AddDays(1).AddHours(3).AddMinutes(30).AddSeconds(10);
            var durationText = FormatUtils.GetDuration(dateTimeFuture - dateTime);
            Assert.AreEqual("1d 3h 30m 10s", durationText);
            var sizeText = FormatUtils.GetFileSize(1234567890L);
            Assert.AreEqual("1.15 GB", sizeText);
        }
        [TestMethod]
        public void LogUtilsTests()
        {
            var dateTimeText = FormatUtils.GetDateTime(DateTime.Now, Constants.DateTimeFormat);
            var buffer = new SlidingBuffer<char>(Constants.MaxBufferLength);
            foreach (var chr in dateTimeText.ToCharArray())
            {
                buffer.Push(chr);
            }
            Assert.IsFalse(LogUtils.EndsWithTwoSpaces(buffer));
            buffer.Push(' ');
            Assert.IsFalse(LogUtils.EndsWithTwoSpaces(buffer));
            buffer.Push(' ');
            Assert.IsTrue(LogUtils.EndsWithTwoSpaces(buffer));
            var ts = LogUtils.ExtractTimestamp(buffer.Length, buffer.ToCharArray(), Constants.DateTimeFormat, out var tsLength);
            Assert.IsInstanceOfType<DateTime>(ts);
            Assert.IsGreaterThan(0, tsLength);
            for (var i = 0; i < buffer.Capacity; i++)
            {
                buffer.Push(' ');
            }
            var ts2 = LogUtils.ExtractTimestamp(buffer.Length, buffer.ToCharArray(), Constants.DateTimeFormat, out var tsLength2);
            Assert.IsNull(ts2);
            Assert.AreEqual(0, tsLength2);
        }
        [TestMethod]
        public void PathUtilsTests()
        {
            var realPlainName = $"TestFile{Random.Shared.Next()}{Random.Shared.Next()}{Random.Shared.Next()}{Random.Shared.Next()}";
            var realExtensionPart = ".txt";
            var realFileName = $"{realPlainName}{realExtensionPart}";
            var dirPath = Path.GetTempPath();
            var realFilePath = Path.Combine(dirPath, realFileName);
            File.WriteAllText(realFilePath, "");
            var fileName = PathUtils.GetFileName(realFilePath);
            Assert.IsInstanceOfType<string>(fileName);
            Assert.AreEqual(realPlainName, fileName);
            var dirName = PathUtils.GetDirectoryPath(dirPath);
            Assert.IsInstanceOfType<string>(dirName);
            var filePath = PathUtils.Combine(dirPath, realFileName);
            Assert.IsInstanceOfType<string>(filePath);
            Assert.AreEqual(realFilePath, filePath);
            var dateTime = DateTime.Now;
            var splitFileName = PathUtils.GetSplitFileName(realPlainName, dateTime);
            Assert.StartsWith(realPlainName, splitFileName);
            Assert.EndsWith(realExtensionPart, splitFileName);
            Assert.IsGreaterThan(realFileName.Length, splitFileName.Length);
            var fullDirPath = PathUtils.GetFullPath(dirPath);
            Assert.AreEqual(dirPath, fullDirPath);
            fullDirPath = PathUtils.GetFullPath(".");
            Assert.IsInstanceOfType<string>(fullDirPath);
            Assert.IsGreaterThan(0, fullDirPath.Length);
            var newExtension = ".tmp";
            var newFileName = $"{realPlainName}{newExtension}";
            var newFilePath = PathUtils.ChangeExtension(realFilePath, newExtension);
            Assert.EndsWith(newFileName, newFilePath);
            Assert.AreEqual(newFilePath.Length, realFilePath.Length);
            Assert.IsTrue(PathUtils.FileExists(realFilePath));
            Assert.IsTrue(PathUtils.DirectoryExists(dirPath));
            File.Delete(realFilePath);
            Assert.IsFalse(PathUtils.FileExists(realFilePath));
            Assert.IsFalse(PathUtils.FileExists(null));
            Assert.IsFalse(PathUtils.FileExists(""));
            Assert.IsFalse(PathUtils.DirectoryExists(null));
            Assert.IsFalse(PathUtils.DirectoryExists(""));
        }
        [TestMethod]
        public void ProgramUtilsTests()
        {
            var nameAndVersion = ProgramUtils.GetExecutableNameAndVersion("fallback");
            Assert.IsGreaterThan(0, nameAndVersion.Length);
        }
    }
}
