using Tyuiu.BarminaSK.Sprint6.TaskReview.V28.Lib;

namespace Tyuiu.BarminaSK.Sprint6.TaskReview.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            int[,] matrix = DataService.GenerateMatrix(3, 4, 1, 20);

            for (int j = 0; j < 4; j++)
            {
                bool shouldBeEven = (j % 2 == 0);

                for (int i = 0; i < 3; i++)
                {
                    bool isEven = (matrix[i, j] % 2 == 0);
                    Assert.AreEqual(shouldBeEven, isEven,
                        $"Столбец {j}: ожидается {(shouldBeEven ? "чётное" : "нечётное")}, " +
                        $"а получено {matrix[i, j]}");
                }
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Assert.IsTrue(matrix[i, j] >= 1, $"Значение {matrix[i, j]} меньше 1");
                    Assert.IsTrue(matrix[i, j] <= 20, $"Значение {matrix[i, j]} больше 20");
                }
            }

            double result = DataService.GetMatrix(matrix, 1, 20, 0, 1, 2);

            Assert.AreNotEqual(-1, result, "Метод вернул ошибку -1");

            Assert.IsTrue(result >= 1, $"Результат {result} меньше минимального 1");
            Assert.IsTrue(result <= 20, $"Результат {result} больше максимального 20");

            Assert.IsTrue(result >= 0, $"Результат {result} отрицательный");
        }
    }
}
