using WoWCombatLogSplit.src;

namespace WoWCombatLogSplitTests.src
{
    [TestClass]
    public sealed class SlidingBufferTests
    {
        [TestMethod]
        public void Capacity()
        {
            int[] data = [5, 50, 0];
            foreach (var size in data)
            {
                var buffer = new SlidingBuffer<char>(size);
                Assert.AreEqual(size, buffer.Capacity);
            }
        }
        [TestMethod]
        public void Length()
        {
            char[] data = ['a', 'b', 'c', 'd', 'e'];
            var size = data.Length - 2;
            var buffer = new SlidingBuffer<char>(size);
            Assert.AreEqual(0, buffer.Length);
            for (int i = 0; i < size; i++)
            {
                var chr = data[i];
                buffer.Push(chr);
                Assert.AreEqual(i + 1, buffer.Length);
            }
            for (int i = size; i < data.Length; i++)
            {
                var chr = data[i];
                buffer.Push(chr);
                Assert.AreEqual(size, buffer.Length);
            }
        }
        [TestMethod]
        public void Buffer()
        {
            var buffer = new SlidingBuffer<char>(2);
            buffer.Push('a');
            Assert.AreEqual('a', buffer[^1]);
            Assert.AreEqual('a', buffer[0]);
            buffer.Push('b');
            Assert.AreEqual('b', buffer[^1]);
            Assert.AreEqual('a', buffer[^2]);
            Assert.AreEqual('b', buffer[1]);
            Assert.AreEqual('a', buffer[0]);
            buffer.Push('c');
            Assert.AreEqual('c', buffer[^1]);
            Assert.AreEqual('b', buffer[^2]);
            Assert.AreEqual('c', buffer[1]);
            Assert.AreEqual('b', buffer[0]);
        }
        [TestMethod]
        public void ToCharArray()
        {
            char[] data = ['a', 'b', 'c', 'd', 'e'];
            char[] expected = [];
            var buffer = new SlidingBuffer<char>(3);
            var chars = buffer.ToCharArray();
            Assert.AreEqual(0, chars.Length);
            CollectionAssert.AreEqual(expected, chars);
            for (int i = 0; i < data.Length; i++)
            {
                char chr = data[i];
                buffer.Push(chr);
                chars = buffer.ToCharArray();
                if (i < buffer.Capacity)
                {
                    Assert.AreEqual(i + 1, chars.Length);
                    expected = [.. expected, chr];
                    CollectionAssert.AreEqual(expected, chars);
                }
                else
                {
                    Assert.AreEqual(buffer.Capacity, chars.Length);
                    expected = [.. expected[1..], chr];
                    CollectionAssert.AreEqual(expected, chars);
                }
            }
        }
    }
}
