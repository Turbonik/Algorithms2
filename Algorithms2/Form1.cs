using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Algorithms2.Core;
using Algorithms2.Core.Algorithms2.Core;

namespace Algorithms2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitCharts();
        }

        private void InitCharts()
        {
            chartBuildTime.Series.Clear();
            chartBuildTime.ChartAreas.Clear();
            chartBuildTime.ChartAreas.Add(new ChartArea("BuildArea"));

            chartBuildTime.Series.Add(new Series("Array") { ChartType = SeriesChartType.Line, BorderWidth = 2 });
            chartBuildTime.Series.Add(new Series("List") { ChartType = SeriesChartType.Line, BorderWidth = 2 });

            chartTraversalTime.Series.Clear();
            chartTraversalTime.ChartAreas.Clear();
            chartTraversalTime.ChartAreas.Add(new ChartArea("TraversalArea"));

            chartTraversalTime.Series.Add(new Series("Array") { ChartType = SeriesChartType.Line, BorderWidth = 2 });
            chartTraversalTime.Series.Add(new Series("List") { ChartType = SeriesChartType.Line, BorderWidth = 2 });
        }

        private int[] GenerateSizes()
        {
            int nMin = int.Parse(textNmin.Text);
            int nMax = int.Parse(textNmax.Text);
            int points = int.Parse(textPoints.Text);

            if (points < 2) points = 2;

            int[] sizes = new int[points];
            double step = (nMax - nMin) / (double)(points - 1);

            for (int i = 0; i < points; i++)
                sizes[i] = (int)(nMin + step * i);

            return sizes;
        }

        private string GenerateTestString(int n)
        {
            switch (comboTestType.SelectedIndex)
            {
                case 0: return TextGenerators.RandomString(n, 5);
                case 1: return TextGenerators.RandomString(n, 26);
                case 2: return TextGenerators.WorstCase(n);
                case 3: return TextGenerators.BestCase(n);
                case 4: return textRealText.Text + "#";
                default: return TextGenerators.RandomString(n, 5);
            }
        }

        private double MeasureTraversal(ISuffixTree tree)
        {
            var sw = Stopwatch.StartNew();
            tree.Traverse();
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            InitCharts();
            dataGridStats.Rows.Clear();

            var sizes = GenerateSizes();

            foreach (int n in sizes)
            {
                string text = GenerateTestString(n);

                var sw = Stopwatch.StartNew();
                var treeArray = new SuffixTreeArray(text);
                for (int i = 0; i < text.Length; i++)
                    treeArray.InsertSuffix(i);
                sw.Stop();
                double timeArray = sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                var treeList = new SuffixTreeList(text);
                for (int i = 0; i < text.Length; i++)
                    treeList.InsertSuffix(i);
                sw.Stop();
                double timeList = sw.Elapsed.TotalMilliseconds;

                double dfsArray = MeasureTraversal(treeArray);
                double dfsList = MeasureTraversal(treeList);

                treeArray.ComputeStats();
                treeList.ComputeStats();

                chartBuildTime.Series["Array"].Points.AddXY(n, timeArray);
                chartBuildTime.Series["List"].Points.AddXY(n, timeList);

                chartTraversalTime.Series["Array"].Points.AddXY(n, dfsArray);
                chartTraversalTime.Series["List"].Points.AddXY(n, dfsList);

                dataGridStats.Rows.Add(n, treeArray.InternalNodes, treeArray.AverageEdges, "Array");
                dataGridStats.Rows.Add(n, treeList.InternalNodes, treeList.AverageEdges, "List");
            }
        }
    }
}
