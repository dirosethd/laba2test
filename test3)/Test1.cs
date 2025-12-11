namespace test3_
{
    [TestClass]
    public class ArrayTests
    {
        [TestMethod]
        public void TestAllOperations()
        {
            double[] arr = { 3.5, 1.2, 4.8, 2.1, 0.7 };

            Assert.AreEqual(5, arr.Length);
            Assert.AreEqual(2.46, arr.Average(), 0.01);
            Assert.AreEqual(4.8, arr.Max(), 0.0001);
            Assert.AreEqual(0.7, arr.Min(), 0.0001);
        }
    }
}