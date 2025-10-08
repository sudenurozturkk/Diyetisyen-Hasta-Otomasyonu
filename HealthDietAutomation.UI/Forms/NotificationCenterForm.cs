using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraBars;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.UI.Forms
{
    public partial class NotificationCenterForm : XtraForm
    {
        private readonly NotificationService _notificationService;
        private GridControl gridNotifications;
        private GridView gridViewNotifications;
        private BarManager barManager;
        private Bar toolBar;
        private BarButtonItem btnRefresh;
        private BarButtonItem btnMarkRead;
        private BarButtonItem btnMarkAllRead;
        private BarButtonItem btnDelete;
        private BarButtonItem btnAction;
        private LabelControl lblUnreadCount;
        private CheckEdit chkShowOnlyUnread;

        public NotificationCenterForm()
        {
            InitializeComponent();
            _notificationService = new NotificationService();
            LoadNotifications();
        }

        private void InitializeComponent()
        {
            this.gridNotifications = new DevExpress.XtraGrid.GridControl();
            this.gridViewNotifications = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.barManager = new DevExpress.XtraBars.BarManager();
            this.toolBar = new DevExpress.XtraBars.Bar();
            this.btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.btnMarkRead = new DevExpress.XtraBars.BarButtonItem();
            this.btnMarkAllRead = new DevExpress.XtraBars.BarButtonItem();
            this.btnDelete = new DevExpress.XtraBars.BarButtonItem();
            this.btnAction = new DevExpress.XtraBars.BarButtonItem();
            this.lblUnreadCount = new DevExpress.XtraEditors.LabelControl();
            this.chkShowOnlyUnread = new DevExpress.XtraEditors.CheckEdit();
            
            ((System.ComponentModel.ISupportInitialize)(this.gridNotifications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewNotifications)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkShowOnlyUnread.Properties)).BeginInit();
            this.SuspendLayout();
            
            // gridNotifications
            this.gridNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridNotifications.Location = new System.Drawing.Point(0, 31);
            this.gridNotifications.MainView = this.gridViewNotifications;
            this.gridNotifications.Name = "gridNotifications";
            this.gridNotifications.Size = new System.Drawing.Size(900, 550);
            
            // gridViewNotifications
            this.gridViewNotifications.GridControl = this.gridNotifications;
            this.gridViewNotifications.Name = "gridViewNotifications";
            this.gridViewNotifications.OptionsBehavior.Editable = false;
            this.gridViewNotifications.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewNotifications.RowCellStyle += GridViewNotifications_RowCellStyle;
            this.gridViewNotifications.DoubleClick += GridViewNotifications_DoubleClick;
            
            // barManager
            this.barManager.Form = this;
            this.barManager.Bars.Add(toolBar);
            this.barManager.Items.AddRange(new BarItem[] {
                btnRefresh, btnMarkRead, btnMarkAllRead, btnDelete, btnAction
            });
            
            // toolBar
            this.toolBar.BarName = "Tools";
            this.toolBar.DockCol = 0;
            this.toolBar.DockRow = 0;
            this.toolBar.DockStyle = BarDockStyle.Top;
            this.toolBar.LinksPersistInfo.AddRange(new[] {
                new LinkPersistInfo(btnRefresh),
                new LinkPersistInfo(btnMarkRead),
                new LinkPersistInfo(btnMarkAllRead),
                new LinkPersistInfo(btnDelete),
                new LinkPersistInfo(btnAction)
            });
            
            // Buttons
            this.btnRefresh.Caption = "Yenile";
            this.btnRefresh.Id = 0;
            this.btnRefresh.ItemClick += BtnRefresh_ItemClick;
            
            this.btnMarkRead.Caption = "Okundu Ýþaretle";
            this.btnMarkRead.Id = 1;
            this.btnMarkRead.ItemClick += BtnMarkRead_ItemClick;
            
            this.btnMarkAllRead.Caption = "Tümünü Okundu Ýþaretle";
            this.btnMarkAllRead.Id = 2;
            this.btnMarkAllRead.ItemClick += BtnMarkAllRead_ItemClick;
            
            this.btnDelete.Caption = "Sil";
            this.btnDelete.Id = 3;
            this.btnDelete.ItemClick += BtnDelete_ItemClick;
            
            this.btnAction.Caption = "Ýþlem Yap";
            this.btnAction.Id = 4;
            this.btnAction.ItemClick += BtnAction_ItemClick;
            
            // lblUnreadCount
            this.lblUnreadCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblUnreadCount.Location = new System.Drawing.Point(0, 581);
            this.lblUnreadCount.Name = "lblUnreadCount";
            this.lblUnreadCount.Size = new System.Drawing.Size(900, 30);
            this.lblUnreadCount.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnreadCount.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            
            // chkShowOnlyUnread
            this.chkShowOnlyUnread.Location = new System.Drawing.Point(10, 35);
            this.chkShowOnlyUnread.Name = "chkShowOnlyUnread";
            this.chkShowOnlyUnread.Size = new System.Drawing.Size(150, 20);
            this.chkShowOnlyUnread.Properties.Caption = "Sadece Okunmayanlar";
            this.chkShowOnlyUnread.CheckedChanged += ChkShowOnlyUnread_CheckedChanged;
            
            // NotificationCenterForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 611);
            this.Controls.Add(this.gridNotifications);
            this.Controls.Add(this.chkShowOnlyUnread);
            this.Controls.Add(this.lblUnreadCount);
            this.Controls.Add(this.barManager.Bars[0]);
            this.Name = "NotificationCenterForm";
            this.Text = "Bildirim Merkezi";
            this.IconOptions.SvgImage = DevExpress.Utils.Svg.SvgImage.FromResources("bell.svg", typeof(NotificationCenterForm).Assembly);
            
            ((System.ComponentModel.ISupportInitialize)(this.gridNotifications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewNotifications)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkShowOnlyUnread.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadNotifications()
        {
            try
            {
                var notifications = chkShowOnlyUnread.Checked
                    ? _notificationService.GetUnreadNotifications(SessionManager.CurrentUserId)
                    : _notificationService.GetUserNotifications(SessionManager.CurrentUserId);
                
                var notificationData = notifications.Select(n => new
                {
                    n.NotificationId,
                    Durum = n.IsRead ? "?" : "?",
                    Tür = GetNotificationTypeText(n.NotificationType),
                    Baþlýk = n.Title,
                    Mesaj = n.Message,
                    Gönderen = n.Sender?.Username ?? "Sistem",
                    Tarih = n.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
                    n.RelatedEntityType,
                    n.RelatedEntityId,
                    n.IsRead
                }).ToList();
                
                gridNotifications.DataSource = notificationData;
                
                // Configure columns
                gridViewNotifications.Columns["NotificationId"].Visible = false;
                gridViewNotifications.Columns["RelatedEntityType"].Visible = false;
                gridViewNotifications.Columns["RelatedEntityId"].Visible = false;
                gridViewNotifications.Columns["IsRead"].Visible = false;
                gridViewNotifications.Columns["Durum"].Width = 40;
                
                gridViewNotifications.BestFitColumns();
                
                // Update unread count
                int unreadCount = _notificationService.GetUnreadCount(SessionManager.CurrentUserId);
                lblUnreadCount.Text = $"Okunmamýþ Bildirim: {unreadCount} | Toplam: {notifications.Count}";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Bildirimler yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetNotificationTypeText(string type)
        {
            switch (type)
            {
                case "AppointmentRequest": return "Randevu Talebi";
                case "AppointmentConfirmed": return "Randevu Onayý";
                case "AppointmentRejected": return "Randevu Reddi";
                case "DietPlanCreated": return "Diyet Planý";
                case "PlanModificationRequest": return "Plan Deðiþiklik Talebi";
                case "ModificationApproved": return "Deðiþiklik Onayý";
                case "ModificationRejected": return "Deðiþiklik Reddi";
                case "Reminder": return "Hatýrlatma";
                default: return type;
            }
        }

        private void GridViewNotifications_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            // Make unread notifications bold
            bool isRead = (bool)gridViewNotifications.GetRowCellValue(e.RowHandle, "IsRead");
            if (!isRead)
            {
                e.Appearance.Font = new System.Drawing.Font(e.Appearance.Font, System.Drawing.FontStyle.Bold);
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(255, 255, 230);
            }
        }

        private void GridViewNotifications_DoubleClick(object sender, EventArgs e)
        {
            var selectedRow = gridViewNotifications.GetFocusedRow();
            if (selectedRow == null) return;
            
            int notificationId = (int)gridViewNotifications.GetFocusedRowCellValue("NotificationId");
            bool isRead = (bool)gridViewNotifications.GetFocusedRowCellValue("IsRead");
            string title = gridViewNotifications.GetFocusedRowCellValue("Baþlýk").ToString();
            string message = gridViewNotifications.GetFocusedRowCellValue("Mesaj").ToString();
            
            // Mark as read if not already
            if (!isRead)
            {
                _notificationService.MarkAsRead(notificationId);
            }
            
            // Show notification details
            XtraMessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            LoadNotifications();
        }

        private void ChkShowOnlyUnread_CheckedChanged(object sender, EventArgs e)
        {
            LoadNotifications();
        }

        private void BtnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadNotifications();
        }

        private void BtnMarkRead_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewNotifications.GetFocusedRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen bir bildirim seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            int notificationId = (int)gridViewNotifications.GetFocusedRowCellValue("NotificationId");
            _notificationService.MarkAsRead(notificationId);
            LoadNotifications();
        }

        private void BtnMarkAllRead_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (XtraMessageBox.Show("Tüm bildirimleri okundu olarak iþaretlemek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _notificationService.MarkAllAsRead(SessionManager.CurrentUserId);
                LoadNotifications();
                XtraMessageBox.Show("Tüm bildirimler okundu olarak iþaretlendi.", "Baþarýlý",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewNotifications.GetFocusedRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen silinecek bildirimi seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (XtraMessageBox.Show("Seçili bildirimi silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int notificationId = (int)gridViewNotifications.GetFocusedRowCellValue("NotificationId");
                string error;
                if (_notificationService.DeleteNotification(notificationId, out error))
                {
                    XtraMessageBox.Show("Bildirim silindi.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNotifications();
                }
                else
                {
                    XtraMessageBox.Show(error, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAction_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewNotifications.GetFocusedRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen bir bildirim seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string notificationType = gridViewNotifications.GetFocusedRowCellValue("RelatedEntityType")?.ToString();
            int? relatedEntityId = gridViewNotifications.GetFocusedRowCellValue("RelatedEntityId") as int?;
            
            if (string.IsNullOrEmpty(notificationType) || !relatedEntityId.HasValue)
            {
                XtraMessageBox.Show("Bu bildirim için iþlem yapýlamaz.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            // Handle different notification types
            switch (notificationType)
            {
                case "Appointment":
                    OpenAppointmentForm(relatedEntityId.Value);
                    break;
                case "DietPlan":
                    OpenDietPlanForm(relatedEntityId.Value);
                    break;
                case "ModificationRequest":
                    OpenModificationForm(relatedEntityId.Value);
                    break;
                default:
                    XtraMessageBox.Show("Bu bildirim türü için iþlem tanýmlý deðil.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void OpenAppointmentForm(int appointmentId)
        {
            // Open appointment management form
            using (var form = new AppointmentManagementForm())
            {
                form.ShowDialog();
                LoadNotifications();
            }
        }

        private void OpenDietPlanForm(int planId)
        {
            // Open diet plan form
            using (var form = new DietPlanManagementForm())
            {
                form.ShowDialog();
                LoadNotifications();
            }
        }

        private void OpenModificationForm(int requestId)
        {
            XtraMessageBox.Show($"Deðiþiklik talebi #{requestId} görüntüleniyor...", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
