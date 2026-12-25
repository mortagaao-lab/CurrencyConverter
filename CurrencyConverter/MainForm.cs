using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class MainForm : Form
    {
        private readonly Panel sidebar = new Panel();
        private readonly Panel content = new Panel();
        private readonly List<Button> menuButtons = new List<Button>();
        private bool collapsed;
        private readonly FavoritesStore favorites = new FavoritesStore();
        private static readonly RateArchive archive = new RateArchive();
        public bool LogoutRequested { get; private set; }

        public MainForm()
        {
            Text = "Currency Converter Application";
            ClientSize = new Size(950, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 11F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            content.Dock = DockStyle.Fill;
            sidebar.Dock = DockStyle.Left; // بتظهر على اليمين بسبب RightToLeftLayout
            sidebar.Width = 200;
            sidebar.BackColor = Color.FromArgb(23, 59, 94);
            Controls.Add(content);
            Controls.Add(sidebar);

            // الإضافة بالعكس لأن Dock.Top بيرتب من تحت لفوق
            AddMenuButton("تسجيل الخروج", (s, e) => { LogoutRequested = true; Close(); });
            AddMenuButton("التحليل التاريخي", (s, e) => Open(new AnalysisPage(archive)));
            AddMenuButton("المفضلة", (s, e) => Open(new FavoritesPage(favorites,
            (from, to) => BeginInvoke(new Action(() =>
            Open(new ConvertPage(archive, favorites, from, to)))))));
            AddMenuButton("تحويل العملات", (s, e) => Open(new ConvertPage(archive, favorites)));
            AddMenuButton("أسعار العملات", (s, e) => Open(new RatesPage(archive)));
            AddMenuButton("الرئيسية", (s, e) => Open(new HomePage()));

            Button toggle = CreateButton("☰ القائمة");
            toggle.Click += (s, e) => ToggleSidebar();
            sidebar.Controls.Add(toggle);

            string folder = System.IO.Path.Combine(Application.StartupPath, "Data");
            if (System.IO.Directory.Exists(folder))
                archive.LoadFiles(System.IO.Directory.GetFiles(folder, "*.json"));

            Open(new HomePage());
        }

        private Button CreateButton(string text)
        {
            var button = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void AddMenuButton(string text, EventHandler onClick)
        {
            Button button = CreateButton(text);
            button.Click += onClick;
            menuButtons.Add(button);
            sidebar.Controls.Add(button);
        }

        private void ToggleSidebar()
        {
            collapsed = !collapsed;
            sidebar.Width = collapsed ? 50 : 200;
            foreach (Button button in menuButtons)
                button.Visible = !collapsed;
        }

        private void Open(BasePage page)
        {
            while (content.Controls.Count > 0)
                content.Controls[0].Dispose();

            content.Controls.Add(page);
            page.LoadData();
            page.Show();

            foreach (Button button in menuButtons)
                button.BackColor = button.Text == page.Title
                    ? Color.FromArgb(34, 105, 163)
                    : sidebar.BackColor;
        }
    }
}