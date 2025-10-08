using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.UI.Forms
{
    public partial class CreatePatientFromRequestForm : XtraForm
    {
        private readonly PatientService _patientService;
        private readonly AppointmentRequestService _appointmentRequestService;
        private readonly AppointmentRequest _request;
        
        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private TextEdit txtName;
        private TextEdit txtSurname;
        private TextEdit txtPhone;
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
        private LabelControl lblRequestInfo;

        public CreatePatientFromRequestForm(AppointmentRequest request)
        {
            _request = request;
            InitializeComponent();
            _patientService = new PatientService();
            _appointmentRequestService = new AppointmentRequestService();
            
            PopulateFromRequest();
        }

        private void InitializeComponent()
        {
            this.layoutControl = new DevExpress.XtraLayout.LayoutControl();
            this.lblRequestInfo = new LabelControl();
            this.txtName = new TextEdit();
            this.txtSurname = new TextEdit();
            this.txtPhone = new TextEdit();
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
            this.SuspendLayout();
            
            // lblRequestInfo
            this.lblRequestInfo.Dock = DockStyle.Top;
            this.lblRequestInfo.Location = new System.Drawing.Point(0, 0);
            this.lblRequestInfo.Size = new System.Drawing.Size(600, 80);
            this.lblRequestInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequestInfo.Appearance.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblRequestInfo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblRequestInfo.Padding = new System.Windows.Forms.Padding(15);
            this.lblRequestInfo.AutoSizeMode = LabelAutoSizeMode.Vertical;
            
            // layoutControl
            this.layoutControl.Dock = DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 80);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.Size = new System.Drawing.Size(600, 570);
            
            // Configure controls
            this.txtPhone.Properties.ReadOnly = true;
            this.txtPhone.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            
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
            this.memoGoals.Properties.MaxLength = 500;
            this.txtPassword.Properties.UseSystemPasswordChar = true;
            
            this.btnSave.Text = "Hasta Hesabý Oluþtur";
            this.btnSave.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Appearance.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSave.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSave.Click += BtnSave_Click;
            
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += BtnCancel_Click;
            
            // Layout
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            
            var personalGroup = new DevExpress.XtraLayout.LayoutControlGroup { Text = "Kiþisel Bilgiler" };
            personalGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtName, 
                Text = "Ad*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            personalGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtSurname, 
                Text = "Soyad*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            personalGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtPhone, 
                Text = "Telefon (Otomatik)",
                TextSize = new System.Drawing.Size(120, 13)
            });
            personalGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = dateOfBirth, 
                Text = "Doðum Tarihi*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            layoutGroup.Items.Add(personalGroup);
            
            var healthGroup = new DevExpress.XtraLayout.LayoutControlGroup { Text = "Saðlýk Bilgileri" };
            healthGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = spinHeight, 
                Text = "Boy (cm)*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            healthGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = spinWeight, 
                Text = "Mevcut Kilo (kg)*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            healthGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = spinTargetWeight, 
                Text = "Hedef Kilo (kg)",
                TextSize = new System.Drawing.Size(120, 13)
            });
            healthGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = memoHealthInfo, 
                Text = "Saðlýk Durumu",
                TextSize = new System.Drawing.Size(120, 13)
            });
            healthGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = memoGoals, 
                Text = "Hedefler",
                TextSize = new System.Drawing.Size(120, 13)
            });
            layoutGroup.Items.Add(healthGroup);
            
            var loginGroup = new DevExpress.XtraLayout.LayoutControlGroup { Text = "Sistem Giriþ Bilgileri" };
            loginGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtUsername, 
                Text = "Kullanýcý Adý*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            loginGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtPassword, 
                Text = "Þifre*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            layoutGroup.Items.Add(loginGroup);
            
            var buttonGroup = new DevExpress.XtraLayout.LayoutControlGroup { TextVisible = false };
            buttonGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnSave, TextVisible = false });
            buttonGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnCancel, TextVisible = false });
            layoutGroup.Items.Add(buttonGroup);
            
            this.layoutControl.Root = layoutGroup;
            this.layoutControl.Controls.Add(txtName);
            this.layoutControl.Controls.Add(txtSurname);
            this.layoutControl.Controls.Add(txtPhone);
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
            
            // CreatePatientFromRequestForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 650);
            this.Controls.Add(this.layoutControl);
            this.Controls.Add(this.lblRequestInfo);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreatePatientFromRequestForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Randevu Talebinden Hasta Hesabý Oluþtur";
            
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void PopulateFromRequest()
        {
            // Update info label
            lblRequestInfo.Text = 
                "ONAYLANMIÞ RANDEVU TALEBÝNDEN HASTA HESABI OLUÞTURMA\n\n" +
                $"Talep Sahibi: {_request.FullName}\n" +
                $"Telefon: {_request.Phone}\n" +
                $"Talep Tarihi: {_request.RequestedDate:dd.MM.yyyy HH:mm}\n" +
                $"Onay Tarihi: {_request.ResponseDate:dd.MM.yyyy HH:mm}\n\n" +
                "Aþaðýdaki formu doldurarak bu kiþi için sistem hesabý oluþturabilirsiniz.";

            // Pre-fill known information
            txtName.Text = _request.Name;
            txtSurname.Text = _request.Surname;
            txtPhone.Text = _request.Phone;
            
            // Suggest username
            var suggestedUsername = $"{_request.Name.ToLower()}.{_request.Surname.ToLower()}";
            txtUsername.Text = suggestedUsername;
            
            // Generate default password
            var defaultPassword = $"{_request.Name.ToLower()}123";
            txtPassword.Text = defaultPassword;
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
                    // Link the request to the created patient
                    _appointmentRequestService.LinkToPatient(_request.RequestId, patientId, out string linkError);
                    
                    // Show success message with login credentials
                    var message = 
                        "HASTA HESABI BAÞARIYLA OLUÞTURULDU!\n\n" +
                        "GÝRÝÞ BÝLGÝLERÝ:\n" +
                        $"Kullanýcý Adý: {txtUsername.Text}\n" +
                        $"Þifre: {txtPassword.Text}\n\n" +
                        "Bu bilgileri hastaya telefon ile iletin.\n" +
                        "Hasta artýk sisteme giriþ yaparak:\n" +
                        "• Diyet planýný görüntüleyebilir\n" +
                        "• Günlük yemek kaydý yapabilir\n" +
                        "• Ýlerleme grafiklerini izleyebilir\n" +
                        "• Size mesaj gönderebilir";

                    XtraMessageBox.Show(message, "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                XtraMessageBox.Show($"Hasta hesabý oluþturulurken hata: {ex.Message}", "Hata",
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