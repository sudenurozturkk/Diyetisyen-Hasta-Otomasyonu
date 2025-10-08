using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class EditPatientForm : XtraForm
    {
        private readonly PatientService _patientService;
        private readonly int _patientId;
        
        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private TextEdit txtName;
        private TextEdit txtSurname;
        private DateEdit dateOfBirth;
        private SpinEdit spinHeight;
        private SpinEdit spinWeight;
        private SpinEdit spinTargetWeight;
        private MemoEdit memoHealthInfo;
        private MemoEdit memoGoals;
        private TextEdit txtUsername;
        private SimpleButton btnSave;
        private SimpleButton btnCancel;

        public EditPatientForm(int patientId)
        {
            _patientId = patientId;
            InitializeComponent();
            _patientService = new PatientService();
            LoadPatientData();
        }

        private void InitializeComponent()
        {
            this.layoutControl = new DevExpress.XtraLayout.LayoutControl();
            this.txtName = new TextEdit();
            this.txtSurname = new TextEdit();
            this.dateOfBirth = new DateEdit();
            this.spinHeight = new SpinEdit();
            this.spinWeight = new SpinEdit();
            this.spinTargetWeight = new SpinEdit();
            this.memoHealthInfo = new MemoEdit();
            this.memoGoals = new MemoEdit();
            this.txtUsername = new TextEdit();
            this.btnSave = new SimpleButton();
            this.btnCancel = new SimpleButton();
            
            // Similar layout to AddPatientForm but txtUsername is ReadOnly
            this.txtUsername.Properties.ReadOnly = true;
            this.txtUsername.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            
            this.btnSave.Text = "Güncelle";
            this.btnSave.Click += BtnSave_Click;
            
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += BtnCancel_Click;
            
            // Layout code similar to AddPatientForm...
            // Simplified for brevity
            
            this.Text = "Hasta Bilgilerini Düzenle";
        }

        private void LoadPatientData()
        {
            try
            {
                var patient = _patientService.GetPatientById(_patientId);
                if (patient != null)
                {
                    txtName.Text = patient.Name;
                    txtSurname.Text = patient.Surname;
                    dateOfBirth.EditValue = patient.DateOfBirth;
                    spinHeight.Value = patient.Height;
                    spinWeight.Value = patient.Weight;
                    spinTargetWeight.Value = patient.TargetWeight ?? 0;
                    memoHealthInfo.Text = patient.HealthInfo;
                    memoGoals.Text = patient.Goals;
                    txtUsername.Text = patient.User?.Username ?? "";
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Hasta bilgileri yüklenemedi: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string error;
                bool success = _patientService.UpdatePatient(
                    _patientId,
                    txtName.Text.Trim(),
                    txtSurname.Text.Trim(),
                    (DateTime)dateOfBirth.EditValue,
                    (decimal)spinHeight.Value,
                    (decimal)spinWeight.Value,
                    spinTargetWeight.Value > 0 ? (decimal?)spinTargetWeight.Value : null,
                    memoHealthInfo.Text.Trim(),
                    memoGoals.Text.Trim(),
                    out error
                );

                if (success)
                {
                    XtraMessageBox.Show("Hasta bilgileri güncellendi.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show(error, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Güncelleme hatasý: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}