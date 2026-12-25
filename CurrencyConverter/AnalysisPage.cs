using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public class AnalysisPage : BasePage
    {
        private readonly RateArchive archive;
        private readonly DateTimePicker dtFrom = new DateTimePicker();
        private readonly DateTimePicker dtTo = new DateTimePicker();
        private readonly ComboBox cmbCode = new ComboBox();
        private readonly Chart chart = new Chart();
        private readonly Label lblStats;

        public override string Title { get { return "التحليل التاريخي"; } }

        public AnalysisPage(RateArchive archive)
        {
            this.archive = archive;

            AddLabel("التحليل التاريخي مقابل الدولار", 16F, 20);
            AddLabel("من تاريخ", 11F, 68);
            AddLabel("إلى تاريخ", 11F, 113);
            AddLabel("العملة", 11F, 68).Left = 370;

            SetupPicker(dtFrom, 65);
            SetupPicker(dtTo, 110);

            cmbCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCode.SetBounds(450, 65, 160, 30);

            var show = new Button { Text = "عرض الرسم" };
            show.SetBounds(450, 108, 160, 34);
            show.Click += (s, e) => DrawChart();

            chart.SetBounds(30, 160, 680, 320);
            var area = new ChartArea("main");
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "F4";
            area.AxisY.Title = "وحدات العملة لكل دولار";
            area.AxisX.Title = "التاريخ";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            chart.ChartAreas.Add(area);

            Controls.Add(cmbCode);
            Controls.Add(show);
            Controls.Add(chart);
            lblStats = AddLabel("", 10F, 495);
        }

        private void SetupPicker(DateTimePicker picker, int y)
        {
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy-MM-dd";
            picker.SetBounds(130, y, 180, 30);
            Controls.Add(picker);
        }

        public override void LoadData()
        {
            if (archive.Sheets.Count == 0) return;

            dtFrom.Value = archive.Sheets[0].Date;
            dtTo.Value = archive.Sheets[archive.Sheets.Count - 1].Date;

            string[] codes = archive.Sheets
                .SelectMany(sheet => sheet.Rates.Select(pair => pair.Key))
                .Distinct()
                .Where(code => code != "USD")
                .ToArray();
            cmbCode.Items.AddRange(codes);
            cmbCode.SelectedItem = "ILS";
        }

        private void DrawChart()
        {
            chart.Series.Clear();
            lblStats.Text = "";

            DateTime from = dtFrom.Value.Date, to = dtTo.Value.Date;
            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يسبق تاريخ النهاية");
                return;
            }

            // الأرشيف مرتب زمنياً، ونأخذ الأيام المتوفرة فقط
            var points = new List<Tuple<DateTime, decimal>>();
            foreach (RateSheet sheet in archive.Sheets)
            {
                decimal rate;
                if (sheet.Date >= from && sheet.Date <= to &&
                    sheet.TryGetRate(cmbCode.Text, out rate))
                    points.Add(Tuple.Create(sheet.Date, rate));
            }

            if (points.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات في هذه الفترة");
                return;
            }

            var series = new Series(cmbCode.Text)
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                XValueType = ChartValueType.String
            };
            foreach (var point in points)
                series.Points.AddXY(
                    point.Item1.ToString("MM-dd", CultureInfo.InvariantCulture),
                    point.Item2);

            chart.ChartAreas[0].AxisX.Interval = points.Count <= 12 ? 1 : 0;
            chart.Series.Add(series);

            lblStats.Text = string.Format(CultureInfo.InvariantCulture,
                "عدد الأيام: {0}  |  أدنى: {1:F4}  |  أعلى: {2:F4}  |  المتوسط: {3:F4}",
                points.Count,
                points.Min(p => p.Item2),
                points.Max(p => p.Item2),
                points.Average(p => p.Item2));
        }
    }
}