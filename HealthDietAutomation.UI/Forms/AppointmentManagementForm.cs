using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraScheduler;
using DevExpress.XtraBars;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.UI.Forms
{
    public partial class AppointmentManagementForm : XtraForm
    {
        private readonly AppointmentService _appointmentService;
        private readonly NotificationService _notificationService;
        private SchedulerControl schedulerControl;
        private SchedulerStorage schedulerStorage;
        private BarManager barManager;
        private Bar toolBar;
        private BarButtonItem btnRefresh;
        private BarButtonItem btnAddSlot;
        private BarButtonItem btnRequestAppointment;
        private BarButtonItem btnApprove;
        private BarButtonItem btnReject;
        private LabelControl lblInfo;
        private bool _isDietitian;

        public AppointmentManagementForm()
        {
            InitializeComponent();
            _appointmentService = new AppointmentService();
            _notificationService = new NotificationService();
            _isDietitian = SessionManager.CurrentUserRole == "Dietitian";
            
            LoadAppointments();
        }

        private void InitializeComponent()
        {
            this.schedulerControl = new DevExpress.XtraScheduler.SchedulerControl();
            this.schedulerStorage = new DevExpress.XtraScheduler.SchedulerStorage();
            this.barManager = new DevExpress.XtraBars.BarManager();
            this.toolBar = new DevExpress.XtraBars.Bar();
            this.btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.btnAddSlot = new DevExpress.XtraBars.BarButtonItem();
            this.btnRequestAppointment = new DevExpress.XtraBars.BarButtonItem();
            this.btnApprove = new DevExpress.XtraBars.BarButtonItem();
            this.btnReject = new DevExpress.XtraBars.BarButtonItem();
            this.lblInfo = new DevExpress.XtraEditors.LabelControl();
            
            ((System.ComponentModel.ISupportInitialize)(this.schedulerControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerStorage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            this.SuspendLayout();
            
            // schedulerStorage
            this.schedulerStorage.Appointments.AutoReload = false;
            
            // schedulerControl
            this.schedulerControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.schedulerControl.Location = new System.Drawing.Point(0, 31);
            this.schedulerControl.Name = "schedulerControl";
            this.schedulerControl.Size = new System.Drawing.Size(1000, 600);
            this.schedulerControl.Start = DateTime.Today;
            this.schedulerControl.Storage = this.schedulerStorage;
            this.schedulerControl.Views.DayView.TimeRulers.Add(new TimeRuler());
            this.schedulerControl.Views.WorkWeekView.Enabled = true;
            this.schedulerControl.Views.WeekView.Enabled = true;
            this.schedulerControl.ActiveViewType = SchedulerViewType.Week;
            this.schedulerControl.EditAppointmentFormShowing += SchedulerControl_EditAppointmentFormShowing;
            this.schedulerControl.InitNewAppointment += SchedulerControl_InitNewAppointment;
            
            // barManager
            this.barManager.Form = this;
            this.barManager.Bars.Add(toolBar);
            this.barManager.Items.AddRange(new BarItem[] {
                btnRefresh, btnAddSlot, btnRequestAppointment, btnApprove, btnReject
            });
            
            // toolBar
            this.toolBar.BarName = "Tools";
            this.toolBar.DockCol = 0;
            this.toolBar.DockRow = 0;
            this.toolBar.DockStyle = BarDockStyle.Top;
            this.toolBar.Text = "Toolbar";
            this.toolBar.LinksPersistInfo.AddRange(new[] {
                new LinkPersistInfo(btnRefresh),
                new LinkPersistInfo(btnAddSlot, _isDietitian),
                new LinkPersistInfo(btnRequestAppointment, !_isDietitian),
                new LinkPersistInfo(btnApprove, _isDietitian),
                new LinkPersistInfo(btnReject, _isDietitian)
            });
            
            // btnRefresh
            this.btnRefresh.Caption = "Yenile";
            this.btnRefresh.Id = 0;
            this.btnRefresh.ItemClick += BtnRefresh_ItemClick;
            
            // btnAddSlot
            this.btnAddSlot.Caption = "Uygun Saat Ekle";
            this.btnAddSlot.Id = 1;
            this.btnAddSlot.ItemClick += BtnAddSlot_ItemClick;
            
            // btnRequestAppointment
            this.btnRequestAppointment.Caption = "Randevu Talep Et";
            this.btnRequestAppointment.Id = 2;
            this.btnRequestAppointment.ItemClick += BtnRequestAppointment_ItemClick;
            
            // btnApprove
            this.btnApprove.Caption = "Onayla";
            this.btnApprove.Id = 3;
            this.btnApprove.ItemClick += BtnApprove_ItemClick;
            
            // btnReject
            this.btnReject.Caption = "Reddet";
            this.btnReject.Id = 4;
            this.btnReject.ItemClick += BtnReject_ItemClick;
            
            // lblInfo
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblInfo.Location = new System.Drawing.Point(0, 631);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1000, 20);
            this.lblInfo.Text = _isDietitian ? 
                "Diyetisyen Modu: Randevularý onaylayabilir/reddedebilir ve uygun saatler ekleyebilirsiniz" :
                "Hasta Modu: Uygun saatlerde randevu talep edebilirsiniz";
            this.lblInfo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            
            // AppointmentManagementForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 651);
            this.Controls.Add(this.schedulerControl);
            this.Controls.Add(this.lblInfo);
            this.Name = "AppointmentManagementForm";
            this.Text = "Randevu Yönetimi";
            
            ((System.ComponentModel.ISupportInitialize)(this.schedulerControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerStorage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadAppointments()
        {
            try
            {
                var appointments = _appointmentService.GetUserAppointments(SessionManager.CurrentUserId);
                
                schedulerStorage.Appointments.Clear();
                
                foreach (var apt in appointments)
                {
                    var schedulerApt = schedulerStorage.CreateAppointment(AppointmentType.Normal);
                    schedulerApt.Subject = _isDietitian ? 
                        $"Hasta: {apt.Patient?.Username ?? "Bilinmiyor"} - {apt.AppointmentType}" :
                        $"Diyetisyen: {apt.Dietitian?.Username ?? "Bilinmiyor"} - {apt.AppointmentType}";
                    schedulerApt.Start = apt.AppointmentDate;
                    schedulerApt.End = apt.AppointmentDate.AddMinutes(apt.DurationMinutes);
                    schedulerApt.Description = $"Durum: {GetStatusText(apt.Status)}\nNotlar: {apt.Notes}";
                    schedulerApt.LabelKey = GetLabelByStatus(apt.Status);
                    schedulerApt.CustomFields["AppointmentId"] = apt.AppointmentId;
                    schedulerApt.CustomFields["Status"] = apt.Status;
                    
                    schedulerStorage.Appointments.Add(schedulerApt);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Randevular yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetStatusText(string status)
        {
            switch (status)
            {
                case "Pending": return "Beklemede";
                case "Confirmed": return "Onaylandý";
                case "Rejected": return "Reddedildi";
                case "Completed": return "Tamamlandý";
                case "Cancelled": return "Ýptal";
                default: return status;
            }
        }

        private int GetLabelByStatus(string status)
        {
            switch (status)
            {
                case "Pending": return 3; // Yellow/Orange
                case "Confirmed": return 2; // Green
                case "Rejected": return 5; // Red
                case "Completed": return 1; // Blue
                default: return 0;
            }
        }

        private void SchedulerControl_InitNewAppointment(object sender, AppointmentEventArgs e)
        {
            // Set default duration to 60 minutes
            e.Appointment.Duration = TimeSpan.FromMinutes(60);
        }

        private void SchedulerControl_EditAppointmentFormShowing(object sender, AppointmentFormEventArgs e)
        {
            // Prevent default edit form for patients
            if (!_isDietitian)
            {
                e.Cancel = true;
                XtraMessageBox.Show("Randevu düzenlemek için yetkiniz yok.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadAppointments();
            XtraMessageBox.Show("Randevular yenilendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAddSlot_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Open dialog to add available slot
            using (var form = new XtraForm())
            {
                form.Text = "Uygun Saat Ekle";
                form.Size = new System.Drawing.Size(400, 250);
                form.StartPosition = FormStartPosition.CenterParent;
                
                var layoutControl = new DevExpress.XtraLayout.LayoutControl { Dock = DockStyle.Fill };
                
                var dateEdit = new DateEdit { EditValue = DateTime.Today.AddDays(1).AddHours(9) };
                dateEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                dateEdit.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
                dateEdit.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
                
                var durationSpin = new SpinEdit { 
                    EditValue = 60, 
                    Properties = { 
                        MinValue = 30, 
                        MaxValue = 180, 
                        Increment = 30 
                    } 
                };
                
                var btnSave = new SimpleButton { Text = "Kaydet", Dock = DockStyle.Bottom };
                
                var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
                layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                    Control = dateEdit, 
                    Text = "Tarih ve Saat",
                    TextSize = new System.Drawing.Size(80, 13)
                });
                layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                    Control = durationSpin, 
                    Text = "Süre (dakika)",
                    TextSize = new System.Drawing.Size(80, 13)
                });
                layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                    Control = btnSave, 
                    TextVisible = false 
                });
                
                layoutControl.Root = layoutGroup;
                form.Controls.Add(layoutControl);
                
                btnSave.Click += (s, args) =>
                {
                    string error;
                    if (_appointmentService.AddAvailableSlot(
                        SessionManager.CurrentUserId,
                        (DateTime)dateEdit.EditValue,
                        (int)durationSpin.EditValue,
                        out error))
                    {
                        XtraMessageBox.Show("Uygun saat eklendi.", "Baþarýlý",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        form.DialogResult = DialogResult.OK;
                        form.Close();
                        LoadAppointments();
                    }
                    else
                    {
                        XtraMessageBox.Show(error, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                
                form.ShowDialog();
            }
        }

        private void BtnRequestAppointment_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (var form = new AppointmentRequestForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAppointments();
                    XtraMessageBox.Show("Randevu talebi gönderildi.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnApprove_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedApt = schedulerControl.SelectedAppointments.FirstOrDefault();
            if (selectedApt == null)
            {
                XtraMessageBox.Show("Lütfen bir randevu seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int appointmentId = (int)selectedApt.CustomFields["AppointmentId"];
            string error;
            
            if (_appointmentService.ApproveAppointment(appointmentId, out error))
            {
                XtraMessageBox.Show("Randevu onaylandý.", "Baþarýlý",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
            }
            else
            {
                XtraMessageBox.Show(error, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReject_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedApt = schedulerControl.SelectedAppointments.FirstOrDefault();
            if (selectedApt == null)
            {
                XtraMessageBox.Show("Lütfen bir randevu seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int appointmentId = (int)selectedApt.CustomFields["AppointmentId"];
            string error;
            
            if (_appointmentService.RejectAppointment(appointmentId, "Uygun deðil", out error))
            {
                XtraMessageBox.Show("Randevu reddedildi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAppointments();
            }
            else
            {
                XtraMessageBox.Show(error, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Helper form for appointment request
    public partial class AppointmentRequestForm : XtraForm
    {
        private readonly AppointmentService _appointmentService;
        private LookUpEdit lookUpDietitian;
        private DateEdit dateEdit;
        private LookUpEdit lookUpType;
        private MemoEdit memoNotes;
        private SimpleButton btnRequest;

        public AppointmentRequestForm()
        {
            InitializeComponent();
            _appointmentService = new AppointmentService();
            LoadDietitians();
        }

        private void InitializeComponent()
        {
            this.lookUpDietitian = new DevExpress.XtraEditors.LookUpEdit();
            this.dateEdit = new DevExpress.XtraEditors.DateEdit();
            this.lookUpType = new DevExpress.XtraEditors.LookUpEdit();
            this.memoNotes = new DevExpress.XtraEditors.MemoEdit();
            this.btnRequest = new DevExpress.XtraEditors.SimpleButton();
            
            var layoutControl = new DevExpress.XtraLayout.LayoutControl();
            layoutControl.Dock = DockStyle.Fill;
            
            // lookUpType
            this.lookUpType.Properties.Items.AddRange(new[] { "Ýlk Görüþme", "Kontrol", "Diyet Planý Güncelleme" });
            this.lookUpType.EditValue = "Ýlk Görüþme";
            
            // dateEdit
            this.dateEdit.EditValue = DateTime.Today.AddDays(1).AddHours(9);
            this.dateEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dateEdit.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.dateEdit.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
            
            // btnRequest
            this.btnRequest.Text = "Randevu Talep Et";
            this.btnRequest.Click += BtnRequest_Click;
            
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = lookUpDietitian, 
                Text = "Diyetisyen",
                TextSize = new System.Drawing.Size(80, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = dateEdit, 
                Text = "Tarih ve Saat",
                TextSize = new System.Drawing.Size(80, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = lookUpType, 
                Text = "Randevu Türü",
                TextSize = new System.Drawing.Size(80, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = memoNotes, 
                Text = "Notlar",
                TextSize = new System.Drawing.Size(80, 13)
            });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { 
                Control = btnRequest, 
                TextVisible = false 
            });
            
            layoutControl.Root = layoutGroup;
            this.Controls.Add(layoutControl);
            
            this.Text = "Randevu Talep Et";
            this.Size = new System.Drawing.Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadDietitians()
        {
            // Placeholder - would load from UserRepository
            lookUpDietitian.Properties.DataSource = new List<object> 
            { 
                new { Id = 2, Name = "Dyt. Ayþe Demir" },
                new { Id = 4, Name = "Dyt. Mehmet Yýlmaz" }
            };
            lookUpDietitian.Properties.DisplayMember = "Name";
            lookUpDietitian.Properties.ValueMember = "Id";
        }

        private void BtnRequest_Click(object sender, EventArgs e)
        {
            if (lookUpDietitian.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen diyetisyen seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dietitianId = (int)lookUpDietitian.EditValue;
            DateTime appointmentDate = (DateTime)dateEdit.EditValue;
            string appointmentType = lookUpType.EditValue?.ToString() ?? "Ýlk Görüþme";
            string notes = memoNotes.Text;
            
            string error;
            if (_appointmentService.RequestAppointment(
                SessionManager.CurrentUserId,
                dietitianId,
                appointmentDate,
                60,
                appointmentType,
                notes,
                out error))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                XtraMessageBox.Show(error, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
