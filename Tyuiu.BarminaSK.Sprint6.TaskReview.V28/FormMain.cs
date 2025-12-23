using System.Drawing.Drawing2D;
using Tyuiu.BarminaSK.Sprint6.TaskReview.V28.Lib;

namespace Tyuiu.BarminaSK.Sprint6.TaskReview.V28
{
    public partial class FormMain : Form
    {
        private int[,] matrix;
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonGenerateMatrix_BSK_Click(object sender, EventArgs e)
        {
            try
            {
                int n = int.Parse(textBoxRows_BSK.Text);
                int m = int.Parse(textBoxCols_BSK.Text);
                int n1 = int.Parse(textBoxMinValue_BSK.Text);
                int n2 = int.Parse(textBoxMaxValue_BSK.Text);

                if (n <= 1 || m <= 1) throw new Exception("N>1 и M>1");
                if (n1 >= n2) throw new Exception("n1 < n2");

                matrix = DataService.GenerateMatrix(n, m, n1, n2);

                ShowMatrix();

                EnableCalculations();
                textBoxRowNumber_BSK.Text = "0";
                textBoxStartIndex_BSK.Text = "0";
                textBoxEndIndex_BSK.Text = "0";
                foreach (DataGridViewColumn column in dataGridViewMatrix_BSK.Columns)
                    column.Width = 40;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"ќшибка: {ex.Message}", "ќшибка");
            }
        }

        private void ShowMatrix()
        {
            dataGridViewMatrix_BSK.Rows.Clear();
            dataGridViewMatrix_BSK.Columns.Clear();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                dataGridViewMatrix_BSK.Columns.Add($"Col{j}", j.ToString());
            }

            for (int i = 0; i < rows; i++)
            {
                dataGridViewMatrix_BSK.Rows.Add();
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix_BSK[j, i].Value = matrix[i, j];
                }
            }
        }

        private void EnableCalculations()
        {
            textBoxRowNumber_BSK.Enabled = true;
            textBoxStartIndex_BSK.Enabled = true;
            textBoxEndIndex_BSK.Enabled = true;
            buttonCalculate_BSK.Enabled = true;
        }

        private void buttonCalculate_BSK_Click(object sender, EventArgs e)
        {
            try
            {
                if (matrix == null)
                {
                    MessageBox.Show("—начала создайте матрицу!");
                    return;
                }

                int r = int.Parse(textBoxRowNumber_BSK.Text);
                int k = int.Parse(textBoxStartIndex_BSK.Text);
                int l = int.Parse(textBoxEndIndex_BSK.Text);
                int n1 = int.Parse(textBoxMinValue_BSK.Text);
                int n2 = int.Parse(textBoxMaxValue_BSK.Text);

                double result = DataService.GetMatrix(matrix, n1, n2, r, k, l);

                if (result == -1)
                {
                    MessageBox.Show("ќшибка в параметрах! ѕроверьте:\n" +
                                  "Х n1 < n2\n" +
                                  "Х K ? L\n" +
                                  "Х R в пределах матрицы\n" +
                                  "Х K и L в пределах столбцов");
                    return;
                }

                textBoxResult_BSK.Text = result.ToString("F3");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ќшибка: {ex.Message}");
            }
        }
    }
}
