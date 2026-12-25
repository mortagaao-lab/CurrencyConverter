using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class RatesPage : BasePage
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            {"USD", "دولار أمريكي"}, {"ILS", "شيكل"}, {"JOD", "دينار أردني"},
            {"EGP", "جنيه مصري"}, {"SAR", "ريال سعودي"}, {"AED", "درهم إماراتي"},
            {"KWD", "دينار كويتي"}, {"QAR", "ريال قطري"}, {"BHD", "دينار بحريني"},
            {"OMR", "ريال عماني"}, {"TRY", "ليرة تركية"}
        };

        private readonly RateArchive archive;
        private readonly ComboBox cmbDate = new ComboBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label status;

        public override string Title { get { return "أسعار العملات"; } }

        public RatesPage(RateArchive archive)
        {
            this.archive = archive;
            AddLabel("أسعار العملات اليومية", 16F, 20);
            AddLabel("التاريخ", 11F, 78);

            cmbDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDate.SetBounds(110, 75, 200, 30);
            cmbDate.SelectedIndexChanged += (s, e) => ShowSheet();

            var import = new Button { Text = "استيراد JSON" };
            import.SetBounds(480, 73, 190, 34);
            import.Click += (s, e) => Import();

            grid.SetBounds(30, 125, 640, 340);
            grid.RightToLeft = RightToLeft.Yes;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.ColumnHeadersHeight = 40;
            grid.Columns.Add("code", "الرمز");
            grid.Columns.Add("name", "العملة");
            grid.Columns.Add("rate", "لكل دولار");

            Controls.Add(cmbDate);
            Controls.Add(import);
            Controls.Add(grid);
            status = AddLabel("", 10F, 480);
        }

        public override void LoadData()
        {
            cmbDate.Items.Clear();
            foreach (RateSheet sheet in archive.Sheets)
                cmbDate.Items.Add(sheet.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

            if (cmbDate.Items.Count > 0)
                cmbDate.SelectedIndex = cmbDate.Items.Count - 1;
            else
                status.Text = "لا توجد أسعار، استورد ملف JSON";
        }

        private void ShowSheet()
        {
            grid.Rows.Clear();
            RateSheet sheet = archive.Sheets[cmbDate.SelectedIndex];
            foreach (KeyValuePair<string, decimal> pair in sheet.Rates)
            {
                string name;
                if (!Names.TryGetValue(pair.Key, out name)) name = pair.Key;
                grid.Rows.Add(pair.Key, name, pair.Value.ToString("F4", CultureInfo.InvariantCulture));
            }
            status.Text = "عدد العملات: " + sheet.Count + "   |   تاريخ البيانات: " + cmbDate.Text;
        }

        private void Import()
        {
            using (var dialog = new OpenFileDialog { Filter = "JSON|*.json", Multiselect = true })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;

                List<string> errors = archive.LoadFiles(dialog.FileNames);
                LoadData();
                if (errors.Count > 0)
                    MessageBox.Show("تعذر قراءة بعض الملفات:\n" + string.Join("\n", errors));
            }
        }
    }
}