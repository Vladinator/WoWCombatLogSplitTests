using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class FileReaderTests
    {
        private static string FilePath = string.Empty;
        private static string Data = string.Empty;
        [AssemblyInitialize]
        public static void AssemblyInitialize(TestContext testContext)
        {
            FilePath = Path.GetTempFileName();
            Data = "ABC\r\nDEF\t123\r\nGHI\r\n";
            File.WriteAllText(FilePath, Data);
        }
        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
            File.Delete(FilePath);
        }
        [TestMethod]
        public void Read()
        {
            var index = -1;
            FileReader.Read(FilePath, (args) =>
            {
                var chr = Data[++index];
                Assert.AreEqual(args.Position, index);
                Assert.AreEqual(args.Char, chr);
            });
        }
        [TestMethod]
        public void ReadBreak()
        {
            var isBreaking = false;
            var breakAt = Data.Length / 2;
            FileReader.Read(FilePath, (args) =>
            {
                if (isBreaking)
                {
                    Assert.Fail();
                }
                if (args.Position == breakAt)
                {
                    args.Break = true;
                    return;
                }
                Assert.IsLessThan(breakAt, args.Position);
            });
        }
        [TestMethod]
        public void ReadBackwards()
        {
            var reverseAt = Data.Length / 2;
            var data = Data[0..reverseAt].ToCharArray();
            var remaining = new List<char>([.. data[..^1], .. data.Reverse()]);
            FileReader.Read(FilePath, (args) =>
            {
                var index = (int)args.Position;
                var chr = data[index];
                Assert.AreEqual(chr, args.Char);
                chr = remaining[0];
                remaining.Remove(chr);
                Assert.AreEqual(chr, args.Char);
                if (args.Position == reverseAt - 1)
                {
                    args.Forward = false;
                }
            });
        }
    }
}
