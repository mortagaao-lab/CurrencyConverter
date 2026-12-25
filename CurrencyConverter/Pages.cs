using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    // الصنف الأب لكل الصفحات
    public abstract class BasePage : Form
    {
        protected BasePage()
        {
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            BackColor = Color.FromArgb(244, 246, 249);
            Font = new Font("Segoe UI", 11F);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
        }

        public abstract string Title { get; }

        public virtual void LoadData() { }

        protected Label AddLabel(string text, float size, int y)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", size),
                Location = new Point(30, y)
            };
            Controls.Add(label);
            return label;
        }
    }

    public class HomePage : BasePage
    {
        public override string Title { get { return "الرئيسية"; } }

        public HomePage()
        {
            AddLabel("نظام تحويل العملات", 18F, 30);
            AddLabel("مرحباً بك في نظام تحويل العملات", 14F, 90);
            AddLabel("إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً", 11F, 135);
            AddLabel("اختر إحدى الوظائف من القائمة الجانبية", 11F, 175);
        }
    }

    // صفحة مؤقتة لحد ما نعمل الصفحات الحقيقية
    public class PlaceholderPage : BasePage
    {
        private readonly string title;

        public override string Title { get { return title; } }

        public PlaceholderPage(string title)
        {
            this.title = title;
            AddLabel(title + " (قريباً)", 16F, 30);
        }
    }
}