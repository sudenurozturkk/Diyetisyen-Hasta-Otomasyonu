using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class LoginForm : XtraForm
    {
        private readonly AuthService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
            
            // Set default credentials for demo
            txtUsername.Text = "diyetisyen1";
            txtPassword.Text = "diyet123";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                XtraMessageBox.Show("Lütfen kullanýcý adýný giriniz", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                XtraMessageBox.Show("Lütfen þifrenizi giriniz", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string errorMessage;
            var user = _authService.Login(txtUsername.Text, txtPassword.Text, out errorMessage);

            if (user != null)
            {
                // Store session
                SessionManager.Login(user.UserId, user.Username, user.Role);

                string roleDisplay = user.Role == "Dietitian" ? "Diyetisyen" :
                                    user.Role == "Patient" ? "Hasta" : "Yönetici";

                XtraMessageBox.Show($"Hoþ geldiniz, {user.Username}!\nRol: {roleDisplay}", "Baþarýlý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                
                // Open appropriate dashboard based on role
                if (user.Role == "Dietitian")
                {
                    var dietitianDashboard = new DietitianDashboardForm();
                    dietitianDashboard.FormClosed += (s, args) => this.Close();
                    dietitianDashboard.Show();
                }
                else if (user.Role == "Patient")
                {
                    var mainForm = new MainForm();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    // Admin - open MainForm
                    var mainForm = new MainForm();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
            }
            else
            {
                XtraMessageBox.Show(errorMessage, "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.SelectAll();
                txtPassword.Focus();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Open guest appointment request form
            var result = XtraMessageBox.Show(
                "RANDEVU TALEBÝ\n\n" +
                "Henüz sistemde kaydýnýz bulunmuyorsa, randevu talebinde bulunabilirsiniz.\n" +
                "Doktorumuz talebinizi deðerlendirdikten sonra size dönüþ yapacaktýr.\n\n" +
                "Randevu talebi formu açýlsýn mý?",
                "Misafir Randevu Talebi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (var guestForm = new GuestAppointmentRequestForm())
                {
                    if (guestForm.ShowDialog() == DialogResult.OK)
                    {
                        XtraMessageBox.Show(
                            "Talebiniz baþarýyla kaydedildi!\n\n" +
                            "Doktorumuz en kýsa sürede talebinizi deðerlendirecek ve\n" +
                            "telefon ile size dönüþ yapacaktýr.\n\n" +
                            "Onay sonrasý sistem hesabýnýz oluþturulacak ve\n" +
                            "giriþ bilgileriniz telefon ile tarafýnýza iletilecektir.",
                            "Bilgi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
