using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class ConstantsTests
    {
        [TestMethod]
        public void Constraints()
        {
            Assert.IsGreaterThan(0, Constants.SettingsFileKeys.Length);
            Assert.IsGreaterThan(0, Constants.SettingsDirKeys.Length);
            Assert.IsGreaterThan(0, Constants.SettingsGapKeys.Length);
            Assert.IsGreaterThan(0, Constants.FileIOBufferSize);
            Assert.IsGreaterThan(0, Constants.MinBufferLength);
            Assert.IsGreaterThan(0, Constants.MaxBufferLength);
            Assert.IsLessThan(Constants.MaxBufferLength, Constants.MinBufferLength);
            var date = DateTime.Parse("2020-12-31T16:30:00");
            string[] dateFormats = [
                Constants.DateTimeFormat,
                Constants.DateTimeSplitFormat,
                Constants.DateTimeStringFormat,
            ];
            foreach (var dateFormat in dateFormats)
            {
                Assert.IsGreaterThanOrEqualTo(dateFormat.Length, date.ToString(dateFormat).Length);
            }
            Assert.IsGreaterThan(0, Constants.EnvFile.Length);
        }
    }
}
