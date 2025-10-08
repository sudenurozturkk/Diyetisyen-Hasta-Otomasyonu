using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraTab;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.UI.Forms
{
    public partial class DietitianDashboardForm : RibbonForm
    {
        private readonly PatientService _patientService;
        private readonly MessageService _messageService;
        private readonly AppointmentService _appointmentService;
        private readonly AppointmentRequestService _appointmentRequestService;
        
        private RibbonControl ribbonControl;
        private RibbonPage pagePatients;
        private RibbonPage pageAppointmentRequests;
        private RibbonPage pageAppointments;
        private RibbonPage pageDietPlans;
        private RibbonPage pageReports;
        private RibbonPage pageMessages;
        
        private XtraTabControl tabControl;
        private XtraTabPage tabPatients;
        private XtraTabPage tabAppointmentRequests;
        private XtraTabPage tabAppointments;
        
        // Patient management
        private GridControl gridPatients;
        private GridView gridViewPatients;
        private BarButtonItem btnAddPatient;
        private BarButtonItem btnEditPatient;
        private BarButtonItem btnDeletePatient;
        private BarButtonItem btnRefreshPatients;
        private BarButtonItem btnViewPatientDetails;
        private BarButtonItem btnSendMessage;
        
        // Appointment requests management
        private GridControl gridAppointmentRequests;
        private GridView gridViewAppointmentRequests;
        private BarButtonItem btnApproveRequest;
        private BarButtonItem btnDenyRequest;
        private BarButtonItem btnRefreshRequests;
        private BarButtonItem btnCreatePatientFromRequest;
        
        private LabelControl lblPendingCount;

        public DietitianDashboardForm()
        {
            InitializeComponent();
            _patientService = new PatientService();
            _messageService = new MessageService();
            _appointmentService = new AppointmentService();
            _appointmentRequestService = new AppointmentRequestService();
            
            LoadPatients();
            LoadAppointmentRequests();
        }

        private void InitializeComponent()
        {
            this.ribbonControl = new RibbonControl();
            this.pagePatients = new RibbonPage("Hastalarým");
            this.pageAppointmentRequests = new RibbonPage("Randevu Talepleri");
            this.pageAppointments = new RibbonPage("Randevular");
            this.pageDietPlans = new RibbonPage("Diyet Planlarý");
            this.pageReports = new RibbonPage("Raporlar");
            this.pageMessages = new RibbonPage("Mesajlar");
            
            this.tabControl = new XtraTabControl();
            this.tabPatients = new XtraTabPage();
            this.tabAppointmentRequests = new XtraTabPage();
            this.tabAppointments = new XtraTabPage();
            
            this.gridPatients = new GridControl();
            this.gridViewPatients = new GridView();
            this.gridAppointmentRequests = new GridControl();
            this.gridViewAppointmentRequests = new GridView();
            
            this.btnAddPatient = new BarButtonItem();
            this.btnEditPatient = new BarButtonItem();
            this.btnDeletePatient = new BarButtonItem();
            this.btnRefreshPatients = new BarButtonItem();
            this.btnViewPatientDetails = new BarButtonItem();
            this.btnSendMessage = new BarButtonItem();
            
            this.btnApproveRequest = new BarButtonItem();
            this.btnDenyRequest = new BarButtonItem();
            this.btnRefreshRequests = new BarButtonItem();
            this.btnCreatePatientFromRequest = new BarButtonItem();
            
            this.lblPendingCount = new LabelControl();
            
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPatients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPatients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAppointmentRequests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewAppointmentRequests)).BeginInit();
            this.SuspendLayout();
            
            // ribbonControl
            this.ribbonControl.ExpandCollapseItem.Id = 0;
            this.ribbonControl.MaxItemId = 20;
            this.ribbonControl.Pages.AddRange(new[] {
                pagePatients, pageAppointmentRequests, pageAppointments, pageDietPlans, pageReports, pageMessages
            });
            
            // Ribbon buttons - Patients
            btnAddPatient.Caption = "Yeni Hasta";
            btnAddPatient.Id = 1;
            btnAddPatient.ItemClick += BtnAddPatient_ItemClick;
            
            btnEditPatient.Caption = "Düzenle";
            btnEditPatient.Id = 2;
            btnEditPatient.ItemClick += BtnEditPatient_ItemClick;
            
            btnDeletePatient.Caption = "Sil";
            btnDeletePatient.Id = 3;
            btnDeletePatient.ItemClick += BtnDeletePatient_ItemClick;
            
            btnRefreshPatients.Caption = "Yenile";
            btnRefreshPatients.Id = 4;
            btnRefreshPatients.ItemClick += BtnRefreshPatients_ItemClick;
            
            btnViewPatientDetails.Caption = "Detaylar";
            btnViewPatientDetails.Id = 5;
            btnViewPatientDetails.ItemClick += BtnViewPatientDetails_ItemClick;
            
            btnSendMessage.Caption = "Mesaj Gönder";
            btnSendMessage.Id = 6;
            btnSendMessage.ItemClick += BtnSendMessage_ItemClick;
            
            // Ribbon buttons - Appointment Requests
            btnApproveRequest.Caption = "Onayla";
            btnApproveRequest.Id = 7;
            btnApproveRequest.ItemClick += BtnApproveRequest_ItemClick;
            
            btnDenyRequest.Caption = "Reddet";
            btnDenyRequest.Id = 8;
            btnDenyRequest.ItemClick += BtnDenyRequest_ItemClick;
            
            btnRefreshRequests.Caption = "Yenile";
            btnRefreshRequests.Id = 9;
            btnRefreshRequests.ItemClick += BtnRefreshRequests_ItemClick;
            
            btnCreatePatientFromRequest.Caption = "Hasta Hesabý Oluþtur";
            btnCreatePatientFromRequest.Id = 10;
            btnCreatePatientFromRequest.ItemClick += BtnCreatePatientFromRequest_ItemClick;
            
            ribbonControl.Items.AddRange(new BarItem[] {
                btnAddPatient, btnEditPatient, btnDeletePatient,
                btnRefreshPatients, btnViewPatientDetails, btnSendMessage,
                btnApproveRequest, btnDenyRequest, btnRefreshRequests, btnCreatePatientFromRequest
            });
            
            // Patient ribbon page group
            var groupPatients = new RibbonPageGroup("Hasta Ýþlemleri");
            groupPatients.ItemLinks.Add(btnAddPatient);
            groupPatients.ItemLinks.Add(btnEditPatient);
            groupPatients.ItemLinks.Add(btnDeletePatient);
            groupPatients.ItemLinks.Add(btnRefreshPatients);
            groupPatients.ItemLinks.Add(btnViewPatientDetails);
            groupPatients.ItemLinks.Add(btnSendMessage);
            pagePatients.Groups.Add(groupPatients);
            
            // Appointment Requests ribbon page group
            var groupRequests = new RibbonPageGroup("Talep Ýþlemleri");
            groupRequests.ItemLinks.Add(btnApproveRequest);
            groupRequests.ItemLinks.Add(btnDenyRequest);
            groupRequests.ItemLinks.Add(btnRefreshRequests);
            groupRequests.ItemLinks.Add(btnCreatePatientFromRequest);
            pageAppointmentRequests.Groups.Add(groupRequests);
            
            // tabControl
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 147);
            this.tabControl.Name = "tabControl";
            this.tabControl.Size = new System.Drawing.Size(1200, 553);
            this.tabControl.TabPages.Add(tabPatients);
            this.tabControl.TabPages.Add(tabAppointmentRequests);
            this.tabControl.TabPages.Add(tabAppointments);
            
            // tabPatients
            this.tabPatients.Controls.Add(gridPatients);
            this.tabPatients.Name = "tabPatients";
            this.tabPatients.Size = new System.Drawing.Size(1194, 525);
            this.tabPatients.Text = "Hastalarým";
            
            // tabAppointmentRequests
            var panelRequestInfo = new PanelControl { Dock = DockStyle.Top, Height = 60 };
            this.lblPendingCount.Dock = DockStyle.Fill;
            this.lblPendingCount.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.Appearance.ForeColor = System.Drawing.Color.Red;
            this.lblPendingCount.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblPendingCount.Text = "Bekleyen Randevu Talepleri: 0";
            panelRequestInfo.Controls.Add(lblPendingCount);
            
            this.tabAppointmentRequests.Controls.Add(gridAppointmentRequests);
            this.tabAppointmentRequests.Controls.Add(panelRequestInfo);
            this.tabAppointmentRequests.Name = "tabAppointmentRequests";
            this.tabAppointmentRequests.Size = new System.Drawing.Size(1194, 525);
            this.tabAppointmentRequests.Text = "?? Randevu Talepleri";
            
            // tabAppointments
            this.tabAppointments.Name = "tabAppointments";
            this.tabAppointments.Size = new System.Drawing.Size(1194, 525);
            this.tabAppointments.Text = "Onaylý Randevular";
            
            // gridPatients
            this.gridPatients.Dock = DockStyle.Fill;
            this.gridPatients.MainView = this.gridViewPatients;
            this.gridPatients.Name = "gridPatients";
            
            // gridViewPatients
            this.gridViewPatients.GridControl = this.gridPatients;
            this.gridViewPatients.Name = "gridViewPatients";
            this.gridViewPatients.OptionsBehavior.Editable = false;
            this.gridViewPatients.OptionsView.ShowGroupPanel = false;
            this.gridViewPatients.DoubleClick += GridViewPatients_DoubleClick;
            
            // gridAppointmentRequests
            this.gridAppointmentRequests.Dock = DockStyle.Fill;
            this.gridAppointmentRequests.MainView = this.gridViewAppointmentRequests;
            this.gridAppointmentRequests.Name = "gridAppointmentRequests";
            
            // gridViewAppointmentRequests
            this.gridViewAppointmentRequests.GridControl = this.gridAppointmentRequests;
            this.gridViewAppointmentRequests.Name = "gridViewAppointmentRequests";
            this.gridViewAppointmentRequests.OptionsBehavior.Editable = false;
            this.gridViewAppointmentRequests.OptionsView.ShowGroupPanel = false;
            this.gridViewAppointmentRequests.DoubleClick += GridViewAppointmentRequests_DoubleClick;
            this.gridViewAppointmentRequests.RowCellStyle += GridViewAppointmentRequests_RowCellStyle;
            
            // DietitianDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.ribbonControl);
            this.Name = "DietitianDashboardForm";
            this.Ribbon = this.ribbonControl;
            this.Text = "Doktor Paneli - Hasta & Randevu Yönetimi";
            this.WindowState = FormWindowState.Maximized;
            
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPatients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewPatients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAppointmentRequests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewAppointmentRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadPatients()
        {
            try
            {
                var patients = _patientService.GetDietitianPatients(SessionManager.CurrentUserId);
                
                var patientData = patients.Select(p => new
                {
                    p.PatientId,
                    Ad = p.Name,
                    Soyad = p.Surname,
                    Yaþ = p.Age,
                    Kilo = $"{p.Weight} kg",
                    HedefKilo = p.TargetWeight.HasValue ? $"{p.TargetWeight} kg" : "-",
                    BMI = $"{p.BMI:F1}",
                    Kategori = p.BMICategory,
                    Telefon = "+90 XXX XXX XX XX", // Would come from User entity
                    Hedefler = p.Goals,
                    KayýtTarihi = p.CreatedDate.ToString("dd.MM.yyyy")
                }).ToList();
                
                gridPatients.DataSource = patientData;
                
                // Configure columns
                gridViewPatients.Columns["PatientId"].Visible = false;
                gridViewPatients.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Hastalar yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAppointmentRequests()
        {
            try
            {
                var requests = _appointmentRequestService.GetPendingRequests();
                
                var requestData = requests.Select(r => new
                {
                    r.RequestId,
                    Ad = r.Name,
                    Soyad = r.Surname,
                    Telefon = r.Phone,
                    TalepTarihi = r.RequestedDate.ToString("dd.MM.yyyy HH:mm"),
                    OluþturmaTarihi = r.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    Durum = r.StatusText,
                    r.Status
                }).ToList();
                
                gridAppointmentRequests.DataSource = requestData;
                
                // Configure columns
                gridViewAppointmentRequests.Columns["RequestId"].Visible = false;
                gridViewAppointmentRequests.Columns["Status"].Visible = false;
                gridViewAppointmentRequests.BestFitColumns();
                
                // Update pending count
                var pendingCount = requests.Count(r => r.Status == "Pending");
                lblPendingCount.Text = $"?? Bekleyen Randevu Talepleri: {pendingCount}";
                
                // Update tab text with badge
                if (pendingCount > 0)
                {
                    tabAppointmentRequests.Text = $"?? Randevu Talepleri ({pendingCount})";
                }
                else
                {
                    tabAppointmentRequests.Text = "Randevu Talepleri";
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Randevu talepleri yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridViewAppointmentRequests_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            var view = sender as GridView;
            if (view == null) return;

            var status = view.GetRowCellValue(e.RowHandle, "Status")?.ToString();
            
            if (status == "Pending")
            {
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(255, 255, 220); // Light yellow
                e.Appearance.Font = new System.Drawing.Font(e.Appearance.Font, System.Drawing.FontStyle.Bold);
            }
            else if (status == "Denied")
            {
                e.Appearance.BackColor = System.Drawing.Color.FromArgb(255, 240, 240); // Light red
            }
        }

        // Patient Management Events
        private void BtnAddPatient_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (var form = new AddPatientForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPatients();
                    XtraMessageBox.Show("Yeni hasta baþarýyla eklendi.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEditPatient_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewPatients.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen düzenlenecek hastayý seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = (int)selectedRow["PatientId"];
            using (var form = new EditPatientForm(patientId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPatients();
                }
            }
        }

        private void BtnDeletePatient_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewPatients.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen silinecek hastayý seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = XtraMessageBox.Show(
                "Seçili hastayý silmek istediðinize emin misiniz?\nBu iþlem geri alýnamaz.",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int patientId = (int)selectedRow["PatientId"];
                string error;
                
                if (_patientService.DeletePatient(patientId, out error))
                {
                    XtraMessageBox.Show("Hasta silindi.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatients();
                }
                else
                {
                    XtraMessageBox.Show(error, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefreshPatients_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadPatients();
        }

        private void BtnViewPatientDetails_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewPatients.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen hastayý seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = (int)selectedRow["PatientId"];
            using (var form = new PatientDetailsForm(patientId))
            {
                form.ShowDialog();
            }
        }

        private void BtnSendMessage_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewPatients.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen hastayý seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int patientId = (int)selectedRow["PatientId"];
            var patient = _patientService.GetPatientById(patientId);
            
            using (var form = new SendMessageForm(patient.UserId, patient.FullName))
            {
                form.ShowDialog();
            }
        }

        private void GridViewPatients_DoubleClick(object sender, EventArgs e)
        {
            BtnViewPatientDetails_ItemClick(sender, null);
        }

        // Appointment Request Management Events
        private void BtnApproveRequest_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewAppointmentRequests.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen onaylanacak talebi seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = (int)selectedRow["RequestId"];
            
            var result = XtraMessageBox.Show(
                "Bu randevu talebini onaylamak istediðinize emin misiniz?\n\n" +
                "Onayladýktan sonra hastayý arayarak randevu detaylarýný görüþebilirsiniz.",
                "Randevu Talebi Onayý",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string error;
                if (_appointmentRequestService.ApproveRequest(requestId, SessionManager.CurrentUserId, 
                    "Randevu talebi onaylandý. En kýsa sürede size dönüþ yapýlacaktýr.", out error))
                {
                    XtraMessageBox.Show(
                        "Randevu talebi onaylandý!\n\n" +
                        "Lütfen hastayý arayarak randevu detaylarýný görüþün.\n" +
                        "Randevu sonrasý 'Hasta Hesabý Oluþtur' butonunu kullanarak\n" +
                        "hastanýn sistem hesabýný oluþturabilirsiniz.",
                        "Baþarýlý",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadAppointmentRequests();
                }
                else
                {
                    XtraMessageBox.Show(error, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDenyRequest_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewAppointmentRequests.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen reddedilecek talebi seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = (int)selectedRow["RequestId"];
            
            var result = XtraMessageBox.Show(
                "Bu randevu talebini reddetmek istediðinize emin misiniz?",
                "Randevu Talebi Reddi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string error;
                if (_appointmentRequestService.DenyRequest(requestId, SessionManager.CurrentUserId,
                    "Randevu talebiniz uygun görülmemiþtir.", out error))
                {
                    XtraMessageBox.Show("Randevu talebi reddedildi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointmentRequests();
                }
                else
                {
                    XtraMessageBox.Show(error, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefreshRequests_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadAppointmentRequests();
        }

        private void BtnCreatePatientFromRequest_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewAppointmentRequests.GetFocusedDataRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen bir randevu talebi seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = (int)selectedRow["RequestId"];
            var request = _appointmentRequestService.GetRequestById(requestId);
            
            if (request.Status != "Approved")
            {
                XtraMessageBox.Show("Sadece onaylanmýþ randevu talepleri için hasta hesabý oluþturabilirsiniz.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new CreatePatientFromRequestForm(request))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadPatients();
                    LoadAppointmentRequests();
                    XtraMessageBox.Show(
                        "Hasta hesabý baþarýyla oluþturuldu!\n\n" +
                        "Giriþ bilgileri hastaya telefon ile iletilebilir.",
                        "Baþarýlý",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void GridViewAppointmentRequests_DoubleClick(object sender, EventArgs e)
        {
            BtnApproveRequest_ItemClick(sender, null);
        }
    }
}
