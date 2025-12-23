namespace Tyuiu.BarminaSK.Sprint6.TaskReview.V28
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelCondition_BSK = new Panel();
            groupBoxCondition_BSK = new GroupBox();
            labelCondition_BSK = new Label();
            splitContainerData_BSK = new SplitContainer();
            groupBoxMatrix_BSK = new GroupBox();
            dataGridViewMatrix_BSK = new DataGridView();
            panelCalculation_BSK = new Panel();
            groupBoxCalculation_BSK = new GroupBox();
            textBoxResult_BSK = new TextBox();
            textBoxEndIndex_BSK = new TextBox();
            textBoxStartIndex_BSK = new TextBox();
            textBoxRowNumber_BSK = new TextBox();
            buttonCalculate_BSK = new Button();
            labelResult_BSK = new Label();
            labelEndIndex_BSK = new Label();
            labelStartIndex_BSK = new Label();
            labelRowNumber_BSK = new Label();
            groupBoxInPut_BSK = new GroupBox();
            buttonGenerateMatrix_BSK = new Button();
            textBoxMaxValue_BSK = new TextBox();
            textBoxMinValue_BSK = new TextBox();
            textBoxCols_BSK = new TextBox();
            textBoxRows_BSK = new TextBox();
            labelMaxValue_BSK = new Label();
            labelMinValue_BSK = new Label();
            labelCols_BSK = new Label();
            labelRows_BSK = new Label();
            panelCondition_BSK.SuspendLayout();
            groupBoxCondition_BSK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerData_BSK).BeginInit();
            splitContainerData_BSK.Panel1.SuspendLayout();
            splitContainerData_BSK.Panel2.SuspendLayout();
            splitContainerData_BSK.SuspendLayout();
            groupBoxMatrix_BSK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_BSK).BeginInit();
            panelCalculation_BSK.SuspendLayout();
            groupBoxCalculation_BSK.SuspendLayout();
            groupBoxInPut_BSK.SuspendLayout();
            SuspendLayout();
            // 
            // panelCondition_BSK
            // 
            panelCondition_BSK.Controls.Add(groupBoxCondition_BSK);
            panelCondition_BSK.Dock = DockStyle.Top;
            panelCondition_BSK.Location = new Point(0, 0);
            panelCondition_BSK.Name = "panelCondition_BSK";
            panelCondition_BSK.Size = new Size(1021, 104);
            panelCondition_BSK.TabIndex = 0;
            // 
            // groupBoxCondition_BSK
            // 
            groupBoxCondition_BSK.Controls.Add(labelCondition_BSK);
            groupBoxCondition_BSK.Dock = DockStyle.Fill;
            groupBoxCondition_BSK.Location = new Point(0, 0);
            groupBoxCondition_BSK.Name = "groupBoxCondition_BSK";
            groupBoxCondition_BSK.Size = new Size(1021, 104);
            groupBoxCondition_BSK.TabIndex = 0;
            groupBoxCondition_BSK.TabStop = false;
            groupBoxCondition_BSK.Text = "Условие";
            // 
            // labelCondition_BSK
            // 
            labelCondition_BSK.AutoSize = true;
            labelCondition_BSK.Dock = DockStyle.Fill;
            labelCondition_BSK.Location = new Point(3, 25);
            labelCondition_BSK.Name = "labelCondition_BSK";
            labelCondition_BSK.Size = new Size(973, 63);
            labelCondition_BSK.TabIndex = 0;
            labelCondition_BSK.Text = resources.GetString("labelCondition_BSK.Text");
            // 
            // splitContainerData_BSK
            // 
            splitContainerData_BSK.Dock = DockStyle.Fill;
            splitContainerData_BSK.Location = new Point(0, 104);
            splitContainerData_BSK.Name = "splitContainerData_BSK";
            // 
            // splitContainerData_BSK.Panel1
            // 
            splitContainerData_BSK.Panel1.Controls.Add(groupBoxMatrix_BSK);
            splitContainerData_BSK.Panel1.Controls.Add(panelCalculation_BSK);
            // 
            // splitContainerData_BSK.Panel2
            // 
            splitContainerData_BSK.Panel2.Controls.Add(groupBoxInPut_BSK);
            splitContainerData_BSK.Size = new Size(1021, 460);
            splitContainerData_BSK.SplitterDistance = 773;
            splitContainerData_BSK.TabIndex = 1;
            // 
            // groupBoxMatrix_BSK
            // 
            groupBoxMatrix_BSK.Controls.Add(dataGridViewMatrix_BSK);
            groupBoxMatrix_BSK.Dock = DockStyle.Fill;
            groupBoxMatrix_BSK.Location = new Point(0, 100);
            groupBoxMatrix_BSK.Name = "groupBoxMatrix_BSK";
            groupBoxMatrix_BSK.Size = new Size(773, 360);
            groupBoxMatrix_BSK.TabIndex = 2;
            groupBoxMatrix_BSK.TabStop = false;
            groupBoxMatrix_BSK.Text = "Вывод матрицы:";
            // 
            // dataGridViewMatrix_BSK
            // 
            dataGridViewMatrix_BSK.AllowUserToAddRows = false;
            dataGridViewMatrix_BSK.AllowUserToDeleteRows = false;
            dataGridViewMatrix_BSK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_BSK.ColumnHeadersVisible = false;
            dataGridViewMatrix_BSK.Dock = DockStyle.Fill;
            dataGridViewMatrix_BSK.Location = new Point(3, 25);
            dataGridViewMatrix_BSK.Name = "dataGridViewMatrix_BSK";
            dataGridViewMatrix_BSK.ReadOnly = true;
            dataGridViewMatrix_BSK.RowHeadersVisible = false;
            dataGridViewMatrix_BSK.RowHeadersWidth = 51;
            dataGridViewMatrix_BSK.Size = new Size(767, 332);
            dataGridViewMatrix_BSK.TabIndex = 1;
            // 
            // panelCalculation_BSK
            // 
            panelCalculation_BSK.Controls.Add(groupBoxCalculation_BSK);
            panelCalculation_BSK.Dock = DockStyle.Top;
            panelCalculation_BSK.Location = new Point(0, 0);
            panelCalculation_BSK.Name = "panelCalculation_BSK";
            panelCalculation_BSK.Size = new Size(773, 100);
            panelCalculation_BSK.TabIndex = 0;
            // 
            // groupBoxCalculation_BSK
            // 
            groupBoxCalculation_BSK.Controls.Add(textBoxResult_BSK);
            groupBoxCalculation_BSK.Controls.Add(textBoxEndIndex_BSK);
            groupBoxCalculation_BSK.Controls.Add(textBoxStartIndex_BSK);
            groupBoxCalculation_BSK.Controls.Add(textBoxRowNumber_BSK);
            groupBoxCalculation_BSK.Controls.Add(buttonCalculate_BSK);
            groupBoxCalculation_BSK.Controls.Add(labelResult_BSK);
            groupBoxCalculation_BSK.Controls.Add(labelEndIndex_BSK);
            groupBoxCalculation_BSK.Controls.Add(labelStartIndex_BSK);
            groupBoxCalculation_BSK.Controls.Add(labelRowNumber_BSK);
            groupBoxCalculation_BSK.Dock = DockStyle.Fill;
            groupBoxCalculation_BSK.Location = new Point(0, 0);
            groupBoxCalculation_BSK.Name = "groupBoxCalculation_BSK";
            groupBoxCalculation_BSK.Size = new Size(773, 100);
            groupBoxCalculation_BSK.TabIndex = 0;
            groupBoxCalculation_BSK.TabStop = false;
            groupBoxCalculation_BSK.Text = "Вычисление среднего арифметического";
            // 
            // textBoxResult_BSK
            // 
            textBoxResult_BSK.Location = new Point(642, 61);
            textBoxResult_BSK.Name = "textBoxResult_BSK";
            textBoxResult_BSK.Size = new Size(125, 29);
            textBoxResult_BSK.TabIndex = 8;
            // 
            // textBoxEndIndex_BSK
            // 
            textBoxEndIndex_BSK.Location = new Point(304, 61);
            textBoxEndIndex_BSK.Name = "textBoxEndIndex_BSK";
            textBoxEndIndex_BSK.Size = new Size(125, 29);
            textBoxEndIndex_BSK.TabIndex = 7;
            // 
            // textBoxStartIndex_BSK
            // 
            textBoxStartIndex_BSK.Location = new Point(156, 61);
            textBoxStartIndex_BSK.Name = "textBoxStartIndex_BSK";
            textBoxStartIndex_BSK.Size = new Size(125, 29);
            textBoxStartIndex_BSK.TabIndex = 6;
            // 
            // textBoxRowNumber_BSK
            // 
            textBoxRowNumber_BSK.Location = new Point(12, 61);
            textBoxRowNumber_BSK.Name = "textBoxRowNumber_BSK";
            textBoxRowNumber_BSK.Size = new Size(125, 29);
            textBoxRowNumber_BSK.TabIndex = 5;
            // 
            // buttonCalculate_BSK
            // 
            buttonCalculate_BSK.BackColor = SystemColors.GradientInactiveCaption;
            buttonCalculate_BSK.FlatAppearance.BorderColor = SystemColors.MenuHighlight;
            buttonCalculate_BSK.FlatAppearance.BorderSize = 2;
            buttonCalculate_BSK.FlatStyle = FlatStyle.Flat;
            buttonCalculate_BSK.Location = new Point(450, 30);
            buttonCalculate_BSK.Name = "buttonCalculate_BSK";
            buttonCalculate_BSK.Size = new Size(168, 45);
            buttonCalculate_BSK.TabIndex = 4;
            buttonCalculate_BSK.Text = "Вычислить среднее";
            buttonCalculate_BSK.UseVisualStyleBackColor = false;
            buttonCalculate_BSK.Click += buttonCalculate_BSK_Click;
            // 
            // labelResult_BSK
            // 
            labelResult_BSK.AutoSize = true;
            labelResult_BSK.Location = new Point(642, 30);
            labelResult_BSK.Name = "labelResult_BSK";
            labelResult_BSK.Size = new Size(83, 21);
            labelResult_BSK.TabIndex = 3;
            labelResult_BSK.Text = "Результат:";
            // 
            // labelEndIndex_BSK
            // 
            labelEndIndex_BSK.AutoSize = true;
            labelEndIndex_BSK.Location = new Point(304, 30);
            labelEndIndex_BSK.Name = "labelEndIndex_BSK";
            labelEndIndex_BSK.Size = new Size(80, 21);
            labelEndIndex_BSK.TabIndex = 2;
            labelEndIndex_BSK.Text = "Конец (L):";
            // 
            // labelStartIndex_BSK
            // 
            labelStartIndex_BSK.AutoSize = true;
            labelStartIndex_BSK.Location = new Point(156, 30);
            labelStartIndex_BSK.Name = "labelStartIndex_BSK";
            labelStartIndex_BSK.Size = new Size(93, 21);
            labelStartIndex_BSK.TabIndex = 1;
            labelStartIndex_BSK.Text = "Начало (K): ";
            // 
            // labelRowNumber_BSK
            // 
            labelRowNumber_BSK.AutoSize = true;
            labelRowNumber_BSK.Location = new Point(12, 30);
            labelRowNumber_BSK.Name = "labelRowNumber_BSK";
            labelRowNumber_BSK.Size = new Size(138, 21);
            labelRowNumber_BSK.TabIndex = 0;
            labelRowNumber_BSK.Text = "Номер строки (R):";
            // 
            // groupBoxInPut_BSK
            // 
            groupBoxInPut_BSK.Controls.Add(buttonGenerateMatrix_BSK);
            groupBoxInPut_BSK.Controls.Add(textBoxMaxValue_BSK);
            groupBoxInPut_BSK.Controls.Add(textBoxMinValue_BSK);
            groupBoxInPut_BSK.Controls.Add(textBoxCols_BSK);
            groupBoxInPut_BSK.Controls.Add(textBoxRows_BSK);
            groupBoxInPut_BSK.Controls.Add(labelMaxValue_BSK);
            groupBoxInPut_BSK.Controls.Add(labelMinValue_BSK);
            groupBoxInPut_BSK.Controls.Add(labelCols_BSK);
            groupBoxInPut_BSK.Controls.Add(labelRows_BSK);
            groupBoxInPut_BSK.Dock = DockStyle.Fill;
            groupBoxInPut_BSK.Location = new Point(0, 0);
            groupBoxInPut_BSK.Name = "groupBoxInPut_BSK";
            groupBoxInPut_BSK.Size = new Size(244, 460);
            groupBoxInPut_BSK.TabIndex = 0;
            groupBoxInPut_BSK.TabStop = false;
            groupBoxInPut_BSK.Text = "Параметры матрицы:";
            // 
            // buttonGenerateMatrix_BSK
            // 
            buttonGenerateMatrix_BSK.BackColor = SystemColors.ControlLight;
            buttonGenerateMatrix_BSK.FlatAppearance.BorderColor = SystemColors.MenuHighlight;
            buttonGenerateMatrix_BSK.FlatAppearance.BorderSize = 2;
            buttonGenerateMatrix_BSK.FlatStyle = FlatStyle.Flat;
            buttonGenerateMatrix_BSK.Location = new Point(27, 389);
            buttonGenerateMatrix_BSK.Name = "buttonGenerateMatrix_BSK";
            buttonGenerateMatrix_BSK.Size = new Size(200, 38);
            buttonGenerateMatrix_BSK.TabIndex = 8;
            buttonGenerateMatrix_BSK.Text = "Создать матрицу";
            buttonGenerateMatrix_BSK.UseVisualStyleBackColor = false;
            buttonGenerateMatrix_BSK.Click += buttonGenerateMatrix_BSK_Click;
            // 
            // textBoxMaxValue_BSK
            // 
            textBoxMaxValue_BSK.Location = new Point(27, 327);
            textBoxMaxValue_BSK.Name = "textBoxMaxValue_BSK";
            textBoxMaxValue_BSK.Size = new Size(198, 29);
            textBoxMaxValue_BSK.TabIndex = 7;
            // 
            // textBoxMinValue_BSK
            // 
            textBoxMinValue_BSK.Location = new Point(27, 239);
            textBoxMinValue_BSK.Name = "textBoxMinValue_BSK";
            textBoxMinValue_BSK.Size = new Size(198, 29);
            textBoxMinValue_BSK.TabIndex = 6;
            // 
            // textBoxCols_BSK
            // 
            textBoxCols_BSK.Location = new Point(27, 149);
            textBoxCols_BSK.Name = "textBoxCols_BSK";
            textBoxCols_BSK.Size = new Size(198, 29);
            textBoxCols_BSK.TabIndex = 5;
            // 
            // textBoxRows_BSK
            // 
            textBoxRows_BSK.Location = new Point(25, 61);
            textBoxRows_BSK.Name = "textBoxRows_BSK";
            textBoxRows_BSK.Size = new Size(198, 29);
            textBoxRows_BSK.TabIndex = 4;
            // 
            // labelMaxValue_BSK
            // 
            labelMaxValue_BSK.AutoSize = true;
            labelMaxValue_BSK.Location = new Point(27, 303);
            labelMaxValue_BSK.Name = "labelMaxValue_BSK";
            labelMaxValue_BSK.Size = new Size(174, 21);
            labelMaxValue_BSK.TabIndex = 3;
            labelMaxValue_BSK.Text = "Конец диапазона (n2): ";
            // 
            // labelMinValue_BSK
            // 
            labelMinValue_BSK.AutoSize = true;
            labelMinValue_BSK.Location = new Point(23, 215);
            labelMinValue_BSK.Name = "labelMinValue_BSK";
            labelMinValue_BSK.Size = new Size(178, 21);
            labelMinValue_BSK.TabIndex = 2;
            labelMinValue_BSK.Text = "Начало диапазона (n1):";
            // 
            // labelCols_BSK
            // 
            labelCols_BSK.AutoSize = true;
            labelCols_BSK.Location = new Point(23, 125);
            labelCols_BSK.Name = "labelCols_BSK";
            labelCols_BSK.Size = new Size(195, 21);
            labelCols_BSK.TabIndex = 1;
            labelCols_BSK.Text = "Количество столбцов (M):";
            // 
            // labelRows_BSK
            // 
            labelRows_BSK.AutoSize = true;
            labelRows_BSK.Location = new Point(25, 37);
            labelRows_BSK.Name = "labelRows_BSK";
            labelRows_BSK.Size = new Size(166, 21);
            labelRows_BSK.TabIndex = 0;
            labelRows_BSK.Text = "Количество строк (N):";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1021, 564);
            Controls.Add(splitContainerData_BSK);
            Controls.Add(panelCondition_BSK);
            Name = "FormMain";
            Text = "Спринт 6 | ТаскРевью | Вариант 28 | Бармина С.К.";
            Load += Form1_Load;
            panelCondition_BSK.ResumeLayout(false);
            groupBoxCondition_BSK.ResumeLayout(false);
            groupBoxCondition_BSK.PerformLayout();
            splitContainerData_BSK.Panel1.ResumeLayout(false);
            splitContainerData_BSK.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerData_BSK).EndInit();
            splitContainerData_BSK.ResumeLayout(false);
            groupBoxMatrix_BSK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_BSK).EndInit();
            panelCalculation_BSK.ResumeLayout(false);
            groupBoxCalculation_BSK.ResumeLayout(false);
            groupBoxCalculation_BSK.PerformLayout();
            groupBoxInPut_BSK.ResumeLayout(false);
            groupBoxInPut_BSK.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCondition_BSK;
        private SplitContainer splitContainerData_BSK;
        private GroupBox groupBoxCondition_BSK;
        private DataGridView dataGridViewMatrix_BSK;
        private Panel panelCalculation_BSK;
        private GroupBox groupBoxCalculation_BSK;
        private GroupBox groupBoxInPut_BSK;
        private TextBox textBoxMaxValue_BSK;
        private TextBox textBoxMinValue_BSK;
        private TextBox textBoxCols_BSK;
        private TextBox textBoxRows_BSK;
        private Label labelMaxValue_BSK;
        private Label labelMinValue_BSK;
        private Label labelCols_BSK;
        private Label labelRows_BSK;
        private Button buttonGenerateMatrix_BSK;
        private GroupBox groupBoxMatrix_BSK;
        private TextBox textBoxResult_BSK;
        private TextBox textBoxEndIndex_BSK;
        private TextBox textBoxStartIndex_BSK;
        private TextBox textBoxRowNumber_BSK;
        private Button buttonCalculate_BSK;
        private Label labelResult_BSK;
        private Label labelEndIndex_BSK;
        private Label labelStartIndex_BSK;
        private Label labelRowNumber_BSK;
        private Label labelCondition_BSK;
    }
}
