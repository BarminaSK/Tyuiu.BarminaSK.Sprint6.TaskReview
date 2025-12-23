namespace Tyuiu.BarminaSK.Sprint6.TaskReview.V28.Lib
{
    public class DataService
    {
        public static double GetMatrix(int[,] array, int n1, int n2, int r, int k, int l)
        {
            if (n1 >= n2) return -1;
            if (k > l) return -1;
            if (r < 0 || r >= array.GetLength(0)) return -1;

            double sum = 0;
            int count = 0;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (i == r && j >= k && j <= l) continue;
                    sum += array[i, j];
                    count++;
                }
            }

            return count == 0 ? 0 : Math.Round(sum / count, 3);
        }

        public static int[,] GenerateMatrix(int rows, int cols, int n1, int n2)
        {
            Random rand = new Random();
            int[,] matrix = new int[rows, cols];

            for (int j = 0; j < cols; j++)
            {
                bool needEven = (j % 2 == 0);

                for (int i = 0; i < rows; i++)
                {
                    int value;
                    do
                    {
                        value = rand.Next(n1, n2 + 1);
                    } while ((value % 2 == 0) != needEven);

                    matrix[i, j] = value;
                }
            }

            return matrix;
        }
    }
}