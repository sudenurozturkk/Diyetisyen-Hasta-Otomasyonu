using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class PatientProfileForm : XtraForm
    {
        private readonly PatientService _patientService;
        
        private LabelControl lblPatientInfo;
        private SimpleButton btnClose;

        public PatientProfileForm()
        {
            InitializeComponent();
            _patientService = new PatientService();
            LoadPatientProfile();
        }

        private void InitializeComponent()
        {
            this.lblPatientInfo = new LabelControl();
            this.btnClose = new SimpleButton();
            
            this.SuspendLayout();
            
            // lblPatientInfo
            this.lblPatientInfo.Location = new System.Drawing.Point(20, 20);
            this.lblPatientInfo.Size = new System.Drawing.Size(460, 300);
            this.lblPatientInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPatientInfo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            
            // btnClose
            this.btnClose.Location = new System.Drawing.Point(400, 340);
            this.btnClose.Size = new System.Drawing.Size(80, 30);
            this.btnClose.Text = "Kapat";
            this.btnClose.Click += BtnClose_Click;
            
            // PatientProfileForm
            this.ClientSize = new System.Drawing.Size(500, 380);
            this.Controls.Add(this.lblPatientInfo);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Profilim";
            
            this.ResumeLayout(false);
        }

        private void LoadPatientProfile()
        {
            try
            {
                var patient = _patientService.GetPatientByUserId(SessionManager.CurrentUserId);
                if (patient != null)
                {
                    lblPatientInfo.Text = 
                        $"PROFÝL BÝLGÝLERÝ\n\n" +
                        $"Ad Soyad: {patient.FullName}\n" +
                        $"Yaþ: {patient.Age}\n" +
                        $"Doðum Tarihi: {patient.DateOfBirth:dd.MM.yyyy}\n" +
                        $"Boy: {patient.Height} cm\n" +
                        $"Mevcut Kilo: {patient.Weight} kg\n" +
                        $"Hedef Kilo: {(patient.TargetWeight?.ToString() ?? "Belirtilmemiþ")} kg\n" +
                        $"BMI: {patient.BMI:F1} ({patient.BMICategory})\n" +
                        $"Kayýt Tarihi: {patient.CreatedDate:dd.MM.yyyy}\n\n" +
                        $"SAÐLIK BÝLGÝSÝ:\n{patient.HealthInfo}\n\n" +
                        $"HEDEFLER:\n{patient.Goals}";
                }
                else
                {
                    lblPatientInfo.Text = "Profil bilgileriniz bulunamadý.";
                }
            }
            catch (Exception ex)
            {
                lblPatientInfo.Text = $"Profil yüklenirken hata: {ex.Message}";
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}