namespace test2
{
   
    public class SimpleArrayProductTests
    {
        [TestMethod]
        public void TestProduct()
        {
            double[] array = { 1.5, 2.3, 0.8, 3.1, 1.9 };
            double precision = 0.0001;

            double max = array[0];
            double min = array[0];

            foreach (var num in array)
            {
                if (num > max) max = num;
                if (num < min) min = num;
            }

            double product = max * min;
            double expected = 3.1 * 0.8;

            Assert.AreEqual(expected, product, precision);
        }
    }
}

