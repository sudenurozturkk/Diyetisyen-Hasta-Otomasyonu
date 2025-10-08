using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace HealthDietAutomation.UI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            try
            {
                // Simple test form without database dependency
                XtraMessageBox.Show("Saðlýk & Diyet Takip Sistemi baþlatýlýyor...", "Bilgi");
                
                // Create a simple test form
                var testForm = new XtraForm();
                testForm.Text = "Test Form - Sistem Çalýþýyor";
                testForm.Size = new System.Drawing.Size(400, 300);
                testForm.StartPosition = FormStartPosition.CenterScreen;
                
                var label = new LabelControl();
                label.Text = "? Sistem baþarýyla çalýþýyor!\n\nDevExpress kontrolleri yüklendi.\n\nGerçek uygulamayý çalýþtýrmak için\nveritabaný baðlantýsýný yapýlandýrýn.";
                label.Location = new System.Drawing.Point(50, 50);
                label.Size = new System.Drawing.Size(300, 150);
                
                testForm.Controls.Add(label);
                
                Application.Run(testForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Uygulama baþlatýlýrken hata oluþtu:\n{ex.Message}", 
                    "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}