namespace test4
{
    [TestClass]
    public class SortTests
    {
        [TestMethod]
        public void TestAll()
        {
            int[] arr = { 5, 2, 8, 1, 9, 3 };
            int[] sorted = { 1, 2, 3, 5, 8, 9 };

            
            var bubble = Bubble(arr);
            CollectionAssert.AreEqual(sorted, bubble);

            
            var insert = Insert(arr);
            CollectionAssert.AreEqual(sorted, insert);
        }

        private int[] Bubble(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
                for (int j = 0; j < a.Length - 1; j++)
                    if (a[j] > a[j + 1])
                        (a[j], a[j + 1]) = (a[j + 1], a[j]);
            return a;
        }

        private int[] Insert(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                int val = a[i], j = i - 1;
                while (j >= 0 && a[j] > val)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = val;
            }
            return a;
        }
    }
