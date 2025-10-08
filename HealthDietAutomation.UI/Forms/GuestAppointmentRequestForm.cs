using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class GuestAppointmentRequestForm : XtraForm
    {
        private readonly AppointmentRequestService _requestService;
        
        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private TextEdit txtName;
        private TextEdit txtSurname;
        private TextEdit txtPhone;
        private DateEdit dateRequested;
        private TimeEdit timeRequested;
        private MemoEdit memoNotes;
        private SimpleButton btnSubmit;
        private SimpleButton btnCancel;
        private LabelControl lblInfo;

        public GuestAppointmentRequestForm()
        {
            InitializeComponent();
            _requestService = new AppointmentRequestService();
        }

        private void InitializeComponent()
        {
            this.layoutControl = new DevExpress.XtraLayout.LayoutControl();
            this.txtName = new TextEdit();
            this.txtSurname = new TextEdit();
            this.txtPhone = new TextEdit();
            this.dateRequested = new DateEdit();
            this.timeRequested = new TimeEdit();
            this.memoNotes = new MemoEdit();
            this.btnSubmit = new SimpleButton();
            this.btnCancel = new SimpleButton();
            this.lblInfo = new LabelControl();
            
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSurname.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhone.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateRequested.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeRequested.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoNotes.Properties)).BeginInit();
            this.SuspendLayout();
            
            // layoutControl
            this.layoutControl.Dock = DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 60);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.Size = new System.Drawing.Size(600, 450);
            
            // lblInfo
            this.lblInfo.Dock = DockStyle.Top;
            this.lblInfo.Location = new System.Drawing.Point(0, 0);
            this.lblInfo.Size = new System.Drawing.Size(600, 60);
            this.lblInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblInfo.Appearance.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblInfo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfo.Text = "RANDEVU TALEBÝ\n\n" +
                "Henüz hasta kaydýnýz bulunmuyor. Aþaðýdaki formu doldurarak randevu talebinde bulunabilirsiniz.\n" +
                "Doktorumuz talebinizi deðerlendirdikten sonra size dönüþ yapacaktýr.";
            this.lblInfo.Padding = new System.Windows.Forms.Padding(15);
            this.lblInfo.AutoSizeMode = LabelAutoSizeMode.Vertical;
            
            // Configure controls
            this.txtPhone.Properties.Mask.EditMask = "(\\d\\d\\d) \\d\\d\\d-\\d\\d-\\d\\d";
            this.txtPhone.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Regular;
            
            this.dateRequested.EditValue = DateTime.Today.AddDays(1);
            this.dateRequested.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.dateRequested.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            this.dateRequested.Properties.Mask.EditMask = "dd.MM.yyyy";
            
            this.timeRequested.EditValue = new TimeSpan(10, 0, 0);
            this.timeRequested.Properties.DisplayFormat.FormatString = "HH:mm";
            this.timeRequested.Properties.EditFormat.FormatString = "HH:mm";
            this.timeRequested.Properties.Mask.EditMask = "HH:mm";
            
            this.memoNotes.Properties.MaxLength = 500;
            
            this.btnSubmit.Text = "Talep Gönder";
            this.btnSubmit.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.Appearance.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSubmit.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Click += BtnSubmit_Click;
            
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += BtnCancel_Click;
            
            // Layout
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtName, 
                Text = "Adýnýz*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtSurname, 
                Text = "Soyadýnýz*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = txtPhone, 
                Text = "Telefon Numaranýz*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            
            var dateTimeGroup = new DevExpress.XtraLayout.LayoutControlGroup { 
                Text = "Tercih Ettiðiniz Randevu Zamaný" 
            };
            
            dateTimeGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = dateRequested, 
                Text = "Tarih*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            
            dateTimeGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = timeRequested, 
                Text = "Saat*",
                TextSize = new System.Drawing.Size(120, 13)
            });
            
            layoutGroup.Items.Add(dateTimeGroup);
            
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = memoNotes, 
                Text = "Ek Notlar (Ýsteðe Baðlý)",
                TextSize = new System.Drawing.Size(120, 13)
            });
            
            var buttonGroup = new DevExpress.XtraLayout.LayoutControlGroup { TextVisible = false };
            buttonGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnSubmit, TextVisible = false });
            buttonGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnCancel, TextVisible = false });
            layoutGroup.Items.Add(buttonGroup);
            
            this.layoutControl.Root = layoutGroup;
            this.layoutControl.Controls.Add(txtName);
            this.layoutControl.Controls.Add(txtSurname);
            this.layoutControl.Controls.Add(txtPhone);
            this.layoutControl.Controls.Add(dateRequested);
            this.layoutControl.Controls.Add(timeRequested);
            this.layoutControl.Controls.Add(memoNotes);
            this.layoutControl.Controls.Add(btnSubmit);
            this.layoutControl.Controls.Add(btnCancel);
            
            // GuestAppointmentRequestForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 510);
            this.Controls.Add(this.layoutControl);
            this.Controls.Add(this.lblInfo);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GuestAppointmentRequestForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Randevu Talebi - Misafir";
            
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtName.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSurname.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPhone.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateRequested.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeRequested.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoNotes.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                XtraMessageBox.Show("Lütfen adýnýzý girin.", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSurname.Text))
            {
                XtraMessageBox.Show("Lütfen soyadýnýzý girin.", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSurname.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text.Length < 10)
            {
                XtraMessageBox.Show("Lütfen geçerli bir telefon numarasý girin.", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            var selectedDate = (DateTime)dateRequested.EditValue;
            var selectedTime = (TimeSpan)timeRequested.EditValue;
            var requestedDateTime = selectedDate.Date.Add(selectedTime);

            if (requestedDateTime < DateTime.Now)
            {
                XtraMessageBox.Show("Randevu tarihi geçmiþ bir zaman olamaz.", "Uyarý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int requestId;
                string error;
                
                bool success = _requestService.CreateRequest(
                    txtName.Text.Trim(),
                    txtSurname.Text.Trim(),
                    txtPhone.Text.Trim(),
                    requestedDateTime,
                    out requestId,
                    out error
                );

                if (success)
                {
                    XtraMessageBox.Show(
                        "Randevu talebiniz baþarýyla alýndý!\n\n" +
                        $"Talep No: {requestId}\n" +
                        $"Ad Soyad: {txtName.Text} {txtSurname.Text}\n" +
                        $"Telefon: {txtPhone.Text}\n" +
                        $"Talep Edilen Tarih: {requestedDateTime:dd.MM.yyyy HH:mm}\n\n" +
                        "Doktorumuz en kýsa sürede talebinizi deðerlendirecek ve " +
                        "size telefon ile dönüþ yapacaktýr.\n\n" +
                        "Teþekkür ederiz!",
                        "Baþarýlý",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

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
                XtraMessageBox.Show($"Talep gönderilirken hata oluþtu: {ex.Message}", "Hata",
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
