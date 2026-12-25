using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class FavoritesPage : BasePage
    {
        private readonly FavoritesStore favorites;
        private readonly Action<string, string> usePair;
        private readonly DataGridView grid = new DataGridView();

        public override string Title { get { return "المفضلة"; } }

        public FavoritesPage(FavoritesStore favorites, Action<string, string> usePair)
        {
            this.favorites = favorites;
            this.usePair = usePair;

            AddLabel("التحويلات المفضلة", 16F, 20);

            var use = new Button { Text = "استخدام الزوج" };
            use.SetBounds(30, 65, 160, 34);
            use.Click += (s, e) => UseSelected();

            var delete = new Button { Text = "حذف المحدد" };
            delete.SetBounds(205, 65, 160, 34);
            delete.Click += (s, e) => DeleteSelected();

            grid.SetBounds(30, 115, 640, 340);
            grid.RightToLeft = RightToLeft.Yes;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.ColumnHeadersHeight = 40;
            grid.Columns.Add("from", "من عملة");
            grid.Columns.Add("to", "إلى عملة");
            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) UseSelected(); // تجاهل رؤوس الأعمدة
            };

            Controls.Add(use);
            Controls.Add(delete);
            Controls.Add(grid);
            AddLabel("انقر نقراً مزدوجاً على الصف لاستخدام الزوج", 10F, 470);
        }

        public override void LoadData()
        {
            grid.Rows.Clear();
            foreach (var pair in favorites.Pairs)
                grid.Rows.Add(pair.Item1, pair.Item2);
        }

        private void UseSelected()
        {
            if (grid.CurrentRow == null) return;
            var pair = favorites.Pairs[grid.CurrentRow.Index];
            usePair(pair.Item1, pair.Item2);
        }

        private void DeleteSelected()
        {
            if (grid.CurrentRow == null) return;
            favorites.RemoveAt(grid.CurrentRow.Index);
            LoadData();
        }
    }
}