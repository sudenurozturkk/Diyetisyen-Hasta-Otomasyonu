using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class PatientDetailsForm : XtraForm
    {
        private readonly PatientService _patientService;
        private readonly int _patientId;
        
        private XtraTabControl tabControl;
        private XtraTabPage tabProfile;
        private XtraTabPage tabDietPlan;
        private XtraTabPage tabDailyLogs;
        private XtraTabPage tabProgress;
        private XtraTabPage tabAppointments;
        private XtraTabPage tabMessages;
        
        private LabelControl lblPatientInfo;
        private GridControl gridDietPlan;
        private GridView gridViewDietPlan;
        private GridControl gridDailyLogs;
        private GridView gridViewDailyLogs;

        public PatientDetailsForm(int patientId)
        {
            _patientId = patientId;
            InitializeComponent();
            _patientService = new PatientService();
            LoadPatientDetails();
        }

        private void InitializeComponent()
        {
            this.tabControl = new XtraTabControl();
            this.tabProfile = new XtraTabPage();
            this.tabDietPlan = new XtraTabPage();
            this.tabDailyLogs = new XtraTabPage();
            this.tabProgress = new XtraTabPage();
            this.tabAppointments = new XtraTabPage();
            this.tabMessages = new XtraTabPage();
            
            this.lblPatientInfo = new LabelControl();
            this.gridDietPlan = new GridControl();
            this.gridViewDietPlan = new GridView();
            this.gridDailyLogs = new GridControl();
            this.gridViewDailyLogs = new GridView();
            
            // tabControl
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.TabPages.Add(tabProfile);
            this.tabControl.TabPages.Add(tabDietPlan);
            this.tabControl.TabPages.Add(tabDailyLogs);
            this.tabControl.TabPages.Add(tabProgress);
            this.tabControl.TabPages.Add(tabAppointments);
            this.tabControl.TabPages.Add(tabMessages);
            
            // tabProfile
            this.tabProfile.Text = "?? Profil";
            this.tabProfile.Controls.Add(lblPatientInfo);
            this.lblPatientInfo.Dock = DockStyle.Fill;
            this.lblPatientInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPatientInfo.Padding = new System.Windows.Forms.Padding(20);
            this.lblPatientInfo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            
            // tabDietPlan
            this.tabDietPlan.Text = "??? Diyet Planý";
            this.tabDietPlan.Controls.Add(gridDietPlan);
            this.gridDietPlan.Dock = DockStyle.Fill;
            this.gridDietPlan.MainView = gridViewDietPlan;
            this.gridViewDietPlan.OptionsBehavior.Editable = false;
            
            // tabDailyLogs
            this.tabDailyLogs.Text = "?? Günlük Kayýtlar";
            this.tabDailyLogs.Controls.Add(gridDailyLogs);
            this.gridDailyLogs.Dock = DockStyle.Fill;
            this.gridDailyLogs.MainView = gridViewDailyLogs;
            this.gridViewDailyLogs.OptionsBehavior.Editable = false;
            
            // tabProgress
            this.tabProgress.Text = "?? Ýlerleme";
            
            // tabAppointments
            this.tabAppointments.Text = "?? Randevular";
            
            // tabMessages
            this.tabMessages.Text = "?? Mesajlar";
            
            // PatientDetailsForm
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(tabControl);
            this.Text = "Hasta Detaylarý";
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadPatientDetails()
        {
            try
            {
                var patient = _patientService.GetPatientById(_patientId);
                if (patient != null)
                {
                    this.Text = $"Hasta Detaylarý - {patient.FullName}";
                    
                    lblPatientInfo.Text = 
                        $"HASTA BÝLGÝLERÝ\n\n" +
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
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Hasta detaylarý yüklenemedi: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}