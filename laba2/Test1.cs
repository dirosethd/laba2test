namespace laba2
{
    [TestClass]

    public class MatrixTests
    {
        [TestMethod]
        public void TestSymmetricMatrix()
        {
            double[,] matrix = { { 1, 2 }, { 2, 3 } };
            Assert.IsTrue(IsSymmetric(matrix));
        }

        [TestMethod]
        public void TestNonSymmetricMatrix()
        {
            double[,] matrix = { { 1, 2 }, { 3, 4 } };
            Assert.IsFalse(IsSymmetric(matrix));
        }

        private bool IsSymmetric(double[,] m)
        {
            int n = m.GetLength(0);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < i; j++)
                    if (Math.Abs(m[i, j] - m[j, i]) > 1e-10)
                        return false;
            return true;
        }
    }
}