using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class AddPatientForm : XtraForm
    {
        private readonly PatientService _patientService;
        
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
        private TextEdit txtPassword;
        private SimpleButton btnSave;
        private SimpleButton btnCancel;

        public AddPatientForm()
        {
            InitializeComponent();
            _patientService = new PatientService();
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
            this.txtPassword = new TextEdit();
            this.btnSave = new SimpleButton();
            this.btnCancel = new SimpleButton();
            
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSurname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateOfBirth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinHeight.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinWeight.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinTargetWeight.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoHealthInfo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoGoals.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            this.SuspendLayout();
            
            // layoutControl
            this.layoutControl.Dock = DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 0);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.Size = new System.Drawing.Size(600, 650);
            
            // Configure controls
            this.dateOfBirth.EditValue = DateTime.Today.AddYears(-30);
            this.dateOfBirth.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.dateOfBirth.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            this.dateOfBirth.Properties.Mask.EditMask = "dd.MM.yyyy";
            
            this.spinHeight.EditValue = 170;
            this.spinHeight.Properties.MinValue = 50;
            this.spinHeight.Properties.MaxValue = 250;
            this.spinHeight.Properties.Increment = 1;
            
            this.spinWeight.EditValue = 70;
            this.spinWeight.Properties.MinValue = 20;
            this.spinWeight.Properties.MaxValue = 300;
            this.spinWeight.Properties.Increment = 0.5m;
            this.spinWeight.Properties.DisplayFormat.FormatString = "0.0";
            
            this.spinTargetWeight.EditValue = 65;
            this.spinTargetWeight.Properties.MinValue = 20;
            this.spinTargetWeight.Properties.MaxValue = 300;
            this.spinTargetWeight.Properties.Increment = 0.5m;
            this.spinTargetWeight.Properties.DisplayFormat.FormatString = "0.0";
            
            this.memoHealthInfo.Properties.MaxLength = 500;
            this.txtPassword.Properties.UseSystemPasswordChar = true;
            
            this.btnSave.Text = "Kaydet";
            this.btnSave.Click += BtnSave_Click;
            
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += BtnCancel_Click;
            
            // Layout
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtName, 
                Text = "Ad*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtSurname, 
                Text = "Soyad*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = dateOfBirth, 
                Text = "Doðum Tarihi*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = spinHeight, 
                Text = "Boy (cm)*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = spinWeight, 
                Text = "Kilo (kg)*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = spinTargetWeight, 
                Text = "Hedef Kilo (kg)",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = memoHealthInfo, 
                Text = "Saðlýk Bilgisi",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = memoGoals, 
                Text = "Hedefler",
                TextSize = new System.Drawing.Size(100, 13)
            });
            
            // Login credentials group
            var groupLogin = new DevExpress.XtraLayout.LayoutControlGroup { Text = "Giriþ Bilgileri" };
            groupLogin.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtUsername, 
                Text = "Kullanýcý Adý*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            groupLogin.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtPassword, 
                Text = "Þifre*",
                TextSize = new System.Drawing.Size(100, 13)
            });
            layoutGroup.Items.Add(groupLogin);
            
            // Buttons
            var buttonGroup = new DevExpress.XtraLayout.LayoutControlGroup { TextVisible = false };
            buttonGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnSave, TextVisible = false });
            buttonGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnCancel, TextVisible = false });
            layoutGroup.Items.Add(buttonGroup);
            
            this.layoutControl.Root = layoutGroup;
            this.layoutControl.Controls.Add(txtName);
            this.layoutControl.Controls.Add(txtSurname);
            this.layoutControl.Controls.Add(dateOfBirth);
            this.layoutControl.Controls.Add(spinHeight);
            this.layoutControl.Controls.Add(spinWeight);
            this.layoutControl.Controls.Add(spinTargetWeight);
            this.layoutControl.Controls.Add(memoHealthInfo);
            this.layoutControl.Controls.Add(memoGoals);
            this.layoutControl.Controls.Add(txtUsername);
            this.layoutControl.Controls.Add(txtPassword);
            this.layoutControl.Controls.Add(btnSave);
            this.layoutControl.Controls.Add(btnCancel);
            
            // AddPatientForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 650);
            this.Controls.Add(this.layoutControl);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddPatientForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Yeni Hasta Ekle";
            
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSurname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateOfBirth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinHeight.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinWeight.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinTargetWeight.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoHealthInfo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoGoals.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                XtraMessageBox.Show("Lütfen adý girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                XtraMessageBox.Show("Lütfen soyadý girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSurname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                XtraMessageBox.Show("Lütfen kullanýcý adý girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                XtraMessageBox.Show("Lütfen þifre girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                int patientId;
                string error;
                
                bool success = _patientService.CreatePatient(
                    SessionManager.CurrentUserId,
                    txtName.Text.Trim(),
                    txtSurname.Text.Trim(),
                    (DateTime)dateOfBirth.EditValue,
                    (decimal)spinHeight.Value,
                    (decimal)spinWeight.Value,
                    spinTargetWeight.Value > 0 ? (decimal?)spinTargetWeight.Value : null,
                    memoHealthInfo.Text.Trim(),
                    memoGoals.Text.Trim(),
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    out patientId,
                    out error
                );

                if (success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    XtraMessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kayýt sýrasýnda hata: {ex.Message}", "Hata",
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
