using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class ConvertPage : BasePage
    {
        private readonly RateArchive archive;
        private readonly FavoritesStore favorites;
        private readonly ConversionService service = new ConversionService();
        private readonly ComboBox cmbFrom = new ComboBox();
        private readonly ComboBox cmbTo = new ComboBox();
        private readonly TextBox txtAmount = new TextBox();
        private readonly TextBox txtResult = new TextBox();
        private readonly Label lblDate;
        private readonly Label lblRate;
        private readonly string startFrom;
        private readonly string startTo;
        private RateSheet latest;

        public override string Title { get { return "تحويل العملات"; } }

        public ConvertPage(RateArchive archive, FavoritesStore favorites,
            string from = "USD", string to = "ILS")
        {
            this.archive = archive;
            this.favorites = favorites;
            startFrom = from;
            startTo = to;

            AddLabel("تحويل العملات", 16F, 20);
            lblDate = AddLabel("", 10F, 62);
            AddLabel("من عملة", 11F, 103);
            AddLabel("المبلغ", 11F, 148);
            AddLabel("إلى عملة", 11F, 233);
            AddLabel("المبلغ بعد التحويل", 11F, 278);

            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.SetBounds(200, 100, 250, 30);
            txtAmount.SetBounds(200, 145, 250, 30);
            cmbTo.SetBounds(200, 230, 250, 30);
            txtResult.SetBounds(200, 275, 250, 30);
            txtResult.ReadOnly = true;
            txtAmount.Text = "100";

            Controls.Add(cmbFrom);
            Controls.Add(txtAmount);
            Controls.Add(cmbTo);
            Controls.Add(txtResult);
            AddButton("تبديل العملات", 200, 185, 250, Swap);
            AddButton("تحويل", 200, 325, 110, () => Calculate(true));
            AddButton("إضافة للمفضلة", 320, 325, 130, AddFavorite);

            lblRate = AddLabel("", 11F, 380);
            lblRate.RightToLeft = RightToLeft.No;

            cmbFrom.SelectedIndexChanged += (s, e) => Calculate(false);
            cmbTo.SelectedIndexChanged += (s, e) => Calculate(false);
            txtAmount.TextChanged += (s, e) => Calculate(false);
        }

        private void AddButton(string text, int x, int y, int width, Action action)
        {
            var button = new Button { Text = text };
            button.SetBounds(x, y, width, 34);
            button.Click += (s, e) => action();
            Controls.Add(button);
        }

        public override void LoadData()
        {
            if (archive.Sheets.Count == 0)
            {
                lblDate.Text = "لا توجد أسعار";
                return;
            }

            latest = archive.Sheets[archive.Sheets.Count - 1];
            lblDate.Text = "أحدث تاريخ للأسعار: " +
                latest.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            foreach (KeyValuePair<string, decimal> pair in latest.Rates)
            {
                cmbFrom.Items.Add(pair.Key);
                cmbTo.Items.Add(pair.Key);
            }
            cmbFrom.SelectedItem = startFrom;
            cmbTo.SelectedItem = startTo;
        }

        private void Swap()
        {
            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;
        }

        private void Calculate(bool showError)
        {
            txtResult.Clear();
            lblRate.Text = "";
            if (latest == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string from = cmbFrom.Text, to = cmbTo.Text;
            decimal fromRate, toRate, amount;
            if (!latest.TryGetRate(from, out fromRate) || !latest.TryGetRate(to, out toRate))
                return;

            lblRate.Text = "1 " + from + " = " +
                service.Convert(1m, fromRate, toRate).ToString("F6", CultureInfo.InvariantCulture) +
                " " + to;

            // AllowDecimalPoint يمنع الإشارة السالبة والحروف
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out amount))
            {
                if (showError) MessageBox.Show("أدخل مبلغاً رقمياً غير سالب");
                return;
            }

            try
            {
                txtResult.Text = service.Convert(amount, fromRate, toRate)
                    .ToString("F4", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (OverflowException)
            {
                if (showError) MessageBox.Show("المبلغ كبير جداً");
            }
        }

        private void AddFavorite()
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            bool added = favorites.Add(cmbFrom.Text, cmbTo.Text);
            MessageBox.Show(added ? "تمت الإضافة للمفضلة" : "الزوج موجود مسبقاً");
        }
    }
}