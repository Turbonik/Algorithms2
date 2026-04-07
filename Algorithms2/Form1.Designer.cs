namespace Algorithms2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.tableTop = new System.Windows.Forms.TableLayoutPanel();

            this.labelTestType = new System.Windows.Forms.Label();
            this.comboTestType = new System.Windows.Forms.ComboBox();

            this.labelNmin = new System.Windows.Forms.Label();
            this.textNmin = new System.Windows.Forms.TextBox();

            this.labelNmax = new System.Windows.Forms.Label();
            this.textNmax = new System.Windows.Forms.TextBox();

            this.labelPoints = new System.Windows.Forms.Label();
            this.textPoints = new System.Windows.Forms.TextBox();

            this.labelRealText = new System.Windows.Forms.Label();
            this.textRealText = new System.Windows.Forms.TextBox();

            this.buttonRun = new System.Windows.Forms.Button();

            this.splitCharts = new System.Windows.Forms.SplitContainer();
            this.chartBuildTime = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTraversalTime = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.dataGridStats = new System.Windows.Forms.DataGridView();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInternal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvgEdges = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImpl = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelTop.SuspendLayout();
            this.tableTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitCharts)).BeginInit();
            this.splitCharts.Panel1.SuspendLayout();
            this.splitCharts.Panel2.SuspendLayout();
            this.splitCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBuildTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTraversalTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridStats)).BeginInit();
            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "ЛР2 — Суффиксные деревья";

            // TOP PANEL
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 70;
            this.panelTop.Controls.Add(this.tableTop);

            // TABLE LAYOUT (1 ROW)
            this.tableTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableTop.RowCount = 1;
            this.tableTop.ColumnCount = 11;

            for (int i = 0; i < 11; i++)
                this.tableTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.labelTestType.Text = "Тип теста:";
            this.tableTop.Controls.Add(this.labelTestType, 0, 0);

            this.comboTestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTestType.Width = 260;
            this.comboTestType.Items.AddRange(new object[] {
                "Случайные строки (малый алфавит)",
                "Случайные строки (большой алфавит)",
                "Худший случай (aaaaaa...)",
                "Лучший случай (abcdef...)",
                "Реальный текст"
            });
            this.tableTop.Controls.Add(this.comboTestType, 1, 0);

            this.labelNmin.Text = "N min:";
            this.tableTop.Controls.Add(this.labelNmin, 2, 0);

            this.textNmin.Text = "100";
            this.textNmin.Width = 70;
            this.tableTop.Controls.Add(this.textNmin, 3, 0);

            this.labelNmax.Text = "N max:";
            this.tableTop.Controls.Add(this.labelNmax, 4, 0);

            this.textNmax.Text = "1000";
            this.textNmax.Width = 70;
            this.tableTop.Controls.Add(this.textNmax, 5, 0);

            this.labelPoints.Text = "Точек:";
            this.tableTop.Controls.Add(this.labelPoints, 6, 0);

            this.textPoints.Text = "5";
            this.textPoints.Width = 60;
            this.tableTop.Controls.Add(this.textPoints, 7, 0);

            this.labelRealText.Text = "Реальный:";
            this.tableTop.Controls.Add(this.labelRealText, 8, 0);

            this.textRealText.Width = 200;
            this.tableTop.Controls.Add(this.textRealText, 9, 0);

            this.buttonRun.Text = "Запустить";
            this.buttonRun.Width = 110;
            this.buttonRun.Height = 30;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            this.tableTop.Controls.Add(this.buttonRun, 10, 0);

            // SPLIT CHARTS (SIDE BY SIDE)
            this.splitCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitCharts.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitCharts.SplitterDistance = 700;

            this.splitCharts.Panel1.Controls.Add(this.chartBuildTime);
            this.splitCharts.Panel2.Controls.Add(this.chartTraversalTime);

            this.chartBuildTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTraversalTime.Dock = System.Windows.Forms.DockStyle.Fill;

            // DATA GRID
            this.dataGridStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridStats.Height = 200;
            this.dataGridStats.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSize, this.colInternal, this.colAvgEdges, this.colImpl
            });

            this.colSize.HeaderText = "Размер строки";
            this.colInternal.HeaderText = "Внутренние вершины";
            this.colAvgEdges.HeaderText = "Среднее число рёбер";
            this.colImpl.HeaderText = "Реализация";

            // ADD CONTROLS
            this.Controls.Add(this.splitCharts);
            this.Controls.Add(this.dataGridStats);
            this.Controls.Add(this.panelTop);

            this.panelTop.ResumeLayout(false);
            this.tableTop.ResumeLayout(false);
            this.tableTop.PerformLayout();
            this.splitCharts.Panel1.ResumeLayout(false);
            this.splitCharts.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitCharts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBuildTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTraversalTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridStats)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TableLayoutPanel tableTop;

        private System.Windows.Forms.Label labelTestType;
        private System.Windows.Forms.ComboBox comboTestType;

        private System.Windows.Forms.Label labelNmin;
        private System.Windows.Forms.TextBox textNmin;

        private System.Windows.Forms.Label labelNmax;
        private System.Windows.Forms.TextBox textNmax;

        private System.Windows.Forms.Label labelPoints;
        private System.Windows.Forms.TextBox textPoints;

        private System.Windows.Forms.Label labelRealText;
        private System.Windows.Forms.TextBox textRealText;

        private System.Windows.Forms.Button buttonRun;

        private System.Windows.Forms.SplitContainer splitCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBuildTime;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTraversalTime;

        private System.Windows.Forms.DataGridView dataGridStats;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInternal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvgEdges;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImpl;
    }
}
