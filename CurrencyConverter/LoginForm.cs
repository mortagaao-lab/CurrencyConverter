using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (auth.Validate(txtUser.Text.Trim(), txtPass.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ",
                MessageBoxButtons.OK, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            txtPass.Clear();
            txtPass.Focus();
        }
    }
}