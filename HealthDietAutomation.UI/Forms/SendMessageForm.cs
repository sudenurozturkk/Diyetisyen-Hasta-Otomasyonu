using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class SendMessageForm : XtraForm
    {
        private readonly MessageService _messageService;
        private readonly int _recipientUserId;
        private readonly string _recipientName;
        
        private LabelControl lblRecipient;
        private MemoEdit txtMessage;
        private SimpleButton btnSend;
        private SimpleButton btnCancel;

        public SendMessageForm(int recipientUserId, string recipientName)
        {
            _recipientUserId = recipientUserId;
            _recipientName = recipientName;
            InitializeComponent();
            _messageService = new MessageService();
        }

        private void InitializeComponent()
        {
            this.lblRecipient = new LabelControl();
            this.txtMessage = new MemoEdit();
            this.btnSend = new SimpleButton();
            this.btnCancel = new SimpleButton();
            
            this.SuspendLayout();
            
            // lblRecipient
            this.lblRecipient.Location = new System.Drawing.Point(20, 20);
            this.lblRecipient.Size = new System.Drawing.Size(360, 40);
            this.lblRecipient.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecipient.Appearance.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.lblRecipient.Text = $"Mesaj Gönder: {_recipientName}";
            
            // txtMessage
            this.txtMessage.Location = new System.Drawing.Point(20, 70);
            this.txtMessage.Size = new System.Drawing.Size(360, 200);
            this.txtMessage.Properties.MaxLength = 1000;
            
            // btnSend
            this.btnSend.Location = new System.Drawing.Point(220, 290);
            this.btnSend.Size = new System.Drawing.Size(80, 30);
            this.btnSend.Text = "Gönder";
            this.btnSend.Appearance.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSend.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSend.Click += BtnSend_Click;
            
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(320, 290);
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += BtnCancel_Click;
            
            // SendMessageForm
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.lblRecipient);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Mesaj Gönder";
            
            this.ResumeLayout(false);
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                XtraMessageBox.Show("Lütfen mesaj yazýn.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMessage.Focus();
                return;
            }

            try
            {
                string error;
                bool success = _messageService.SendMessage(
                    SessionManager.CurrentUserId,
                    _recipientUserId,
                    txtMessage.Text.Trim(),
                    out error
                );

                if (success)
                {
                    XtraMessageBox.Show("Mesaj gönderildi.", "Baþarýlý",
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
                XtraMessageBox.Show($"Mesaj gönderilirken hata: {ex.Message}", "Hata",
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