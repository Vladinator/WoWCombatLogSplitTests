using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class SettingsEnvTests
    {
        private static SettingsEnv Create(string? data = null)
        {
            var tempFile = Path.GetTempFileName();
            if (data != null)
            {
                File.WriteAllText(tempFile, data);
            }
            var settings = new SettingsEnv(tempFile);
            settings.Process();
            File.Delete(tempFile);
            return settings;
        }
        [TestMethod]
        public void IsInvalid()
        {
            var filePath = "TestFile.txt";
            var fileFullPath = Path.Combine(AppContext.BaseDirectory, filePath);
            string[] dataSet = [
                $"{Constants.SettingsFileKeys[0]}={filePath}",
                $"{Constants.SettingsFileKeys[1]}={filePath}",
                $"{Constants.SettingsFileKeys[0]} = {filePath}",
                $"{Constants.SettingsFileKeys[1]} = {filePath}",
                $"  {Constants.SettingsFileKeys[0]} = {filePath}  ",
                $"  {Constants.SettingsFileKeys[1]} = {filePath}  ",
            ];
            foreach (var data in dataSet)
            {
                var settings = Create(data);
                Assert.IsFalse(settings.IsValid());
                Assert.AreEqual(filePath, settings.FilePath);
                Assert.AreEqual(fileFullPath, settings.FilePathFull);
            }
        }
        [TestMethod]
        public void IsValid()
        {
            var filePath = Path.GetTempFileName();
            string[] dataSet = [
                $"{Constants.SettingsFileKeys[0]}={filePath}",
                $"{Constants.SettingsFileKeys[1]}={filePath}",
                $"{Constants.SettingsFileKeys[0]} = {filePath}",
                $"{Constants.SettingsFileKeys[1]} = {filePath}",
                $"  {Constants.SettingsFileKeys[0]} = {filePath}  ",
                $"  {Constants.SettingsFileKeys[1]} = {filePath}  ",
            ];
            foreach (var data in dataSet)
            {
                SettingsEnv settings = Create(data);
                Assert.IsTrue(settings.IsValid());
                Assert.AreEqual(filePath, settings.FilePath);
                Assert.AreEqual(filePath, settings.FilePathFull);
            }
            File.Delete(filePath);
        }
    }
}
