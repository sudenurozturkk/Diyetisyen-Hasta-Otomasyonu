using System;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using HealthDietAutomation.BLL;

namespace HealthDietAutomation.UI.Forms
{
    public partial class MainForm : RibbonForm
    {
        private RibbonControl ribbonControl;
        private RibbonPage pageHome;
        private RibbonPage pageAppointments;
        private RibbonPage pageDietPlan;
        private RibbonPage pageDailyLog;
        private RibbonPage pageReports;
        private RibbonPage pageMeals; // Original meal tracking
        private RibbonPage pageExercise; // Original exercise tracking
        
        private RibbonPageGroup groupProfile;
        private RibbonPageGroup groupAppointmentActions;
        private RibbonPageGroup groupDietPlanActions;
        private RibbonPageGroup groupDailyLogActions;
        private RibbonPageGroup groupNotifications;
        private RibbonPageGroup groupMealActions;
        private RibbonPageGroup groupExerciseActions;
        private RibbonPageGroup groupReports;
        
        private BarButtonItem btnProfile;
        private BarButtonItem btnLogout;
        private BarButtonItem btnNotifications;
        
        // Appointment buttons
        private BarButtonItem btnViewAppointments;
        private BarButtonItem btnRequestAppointment; // Patient
        private BarButtonItem btnManageAppointments; // Dietitian
        private BarButtonItem btnManageSlots; // Dietitian
        
        // Diet Plan buttons
        private BarButtonItem btnViewDietPlan; // Patient
        private BarButtonItem btnCreateDietPlan; // Dietitian
        private BarButtonItem btnManagePlans; // Dietitian
        private BarButtonItem btnRequestChange; // Patient
        
        // Daily Log buttons
        private BarButtonItem btnDailyLog;
        private BarButtonItem btnAddMeal;
        private BarButtonItem btnViewProgress;
        
        // Original buttons
        private BarButtonItem btnMealTracking;
        private BarButtonItem btnExerciseTracking;
        private BarButtonItem btnDashboard;
        private BarButtonItem btnAIRecommendations;
        
        private DevExpress.XtraBars.Docking.DockManager dockManager;
        private DevExpress.XtraBars.Docking.DockPanel dockPanelMain;
        
        private bool _isDietitian;
        private bool _isPatient;

        public MainForm()
        {
            InitializeComponent();
            
            _isDietitian = SessionManager.CurrentUserRole == "Dietitian";
            _isPatient = SessionManager.CurrentUserRole == "Patient";
            
            InitializeRibbon();
            LoadWelcomePanel();
        }

        private void InitializeComponent()
        {
            this.ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.dockManager = new DevExpress.XtraBars.Docking.DockManager();
            this.dockPanelMain = new DevExpress.XtraBars.Docking.DockPanel();
            
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager)).BeginInit();
            this.SuspendLayout();
            
            // ribbonControl
            this.ribbonControl.ExpandCollapseItem.Id = 0;
            this.ribbonControl.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl.MaxItemId = 50;
            this.ribbonControl.Name = "ribbonControl";
            this.ribbonControl.Size = new System.Drawing.Size(1200, 147);
            
            // dockManager
            this.dockManager.Form = this;
            
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.ribbonControl);
            this.IsMdiContainer = true;
            this.Name = "MainForm";
            this.Ribbon = this.ribbonControl;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = _isDietitian ? "Diyetisyen Paneli - Saðlýk & Diyet Sistemi" : 
                        _isPatient ? "Hasta Paneli - Saðlýk & Diyet Sistemi" : 
                        "Saðlýk & Diyet Takip Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void InitializeRibbon()
        {
            // Create pages
            pageHome = new RibbonPage("Ana Sayfa");
            
            ribbonControl.Pages.Add(pageHome);
            
            // Role-specific pages
            if (_isDietitian || _isPatient)
            {
                pageAppointments = new RibbonPage("Randevular");
                pageDietPlan = new RibbonPage("Diyet Planý");
                pageDailyLog = new RibbonPage("Günlük Takip");
                
                ribbonControl.Pages.Add(pageAppointments);
                ribbonControl.Pages.Add(pageDietPlan);
                ribbonControl.Pages.Add(pageDailyLog);
            }
            
            // Original pages (available to all)
            pageMeals = new RibbonPage("Beslenme");
            pageExercise = new RibbonPage("Egzersiz");
            pageReports = new RibbonPage("Raporlar");
            
            ribbonControl.Pages.Add(pageMeals);
            ribbonControl.Pages.Add(pageExercise);
            ribbonControl.Pages.Add(pageReports);
            
            // Create button items - Home
            btnProfile = new BarButtonItem { Caption = "Profilim", Id = 1 };
            btnProfile.ItemClick += BtnProfile_ItemClick;
            
            btnNotifications = new BarButtonItem { Caption = "Bildirimler", Id = 2 };
            btnNotifications.ItemClick += BtnNotifications_ItemClick;
            
            btnLogout = new BarButtonItem { Caption = "Çýkýþ", Id = 3 };
            btnLogout.ItemClick += BtnLogout_ItemClick;
            
            // Appointment buttons
            btnViewAppointments = new BarButtonItem { Caption = "Randevularým", Id = 10 };
            btnViewAppointments.ItemClick += BtnViewAppointments_ItemClick;
            
            btnRequestAppointment = new BarButtonItem { Caption = "Randevu Talep Et", Id = 11 };
            btnRequestAppointment.ItemClick += BtnRequestAppointment_ItemClick;
            
            btnManageAppointments = new BarButtonItem { Caption = "Randevu Yönetimi", Id = 12 };
            btnManageAppointments.ItemClick += BtnManageAppointments_ItemClick;
            
            btnManageSlots = new BarButtonItem { Caption = "Uygun Saatler", Id = 13 };
            btnManageSlots.ItemClick += BtnManageSlots_ItemClick;
            
            // Diet Plan buttons
            btnViewDietPlan = new BarButtonItem { Caption = "Planýmý Görüntüle", Id = 20 };
            btnViewDietPlan.ItemClick += BtnViewDietPlan_ItemClick;
            
            btnCreateDietPlan = new BarButtonItem { Caption = "Yeni Plan Oluþtur", Id = 21 };
            btnCreateDietPlan.ItemClick += BtnCreateDietPlan_ItemClick;
            
            btnManagePlans = new BarButtonItem { Caption = "Plan Yönetimi", Id = 22 };
            btnManagePlans.ItemClick += BtnManagePlans_ItemClick;
            
            btnRequestChange = new BarButtonItem { Caption = "Deðiþiklik Talep Et", Id = 23 };
            btnRequestChange.ItemClick += BtnRequestChange_ItemClick;
            
            // Daily Log buttons
            btnDailyLog = new BarButtonItem { Caption = "Günlük Kaydým", Id = 30 };
            btnDailyLog.ItemClick += BtnDailyLog_ItemClick;
            
            btnAddMeal = new BarButtonItem { Caption = "Yemek Ekle", Id = 31 };
            btnAddMeal.ItemClick += BtnAddMeal_ItemClick;
            
            btnViewProgress = new BarButtonItem { Caption = "Ýlerleme", Id = 32 };
            btnViewProgress.ItemClick += BtnViewProgress_ItemClick;
            
            // Original buttons
            btnMealTracking = new BarButtonItem { Caption = "Yemek Takibi", Id = 40 };
            btnMealTracking.ItemClick += BtnMealTracking_ItemClick;
            
            btnExerciseTracking = new BarButtonItem { Caption = "Egzersiz Takibi", Id = 41 };
            btnExerciseTracking.ItemClick += BtnExerciseTracking_ItemClick;
            
            btnDashboard = new BarButtonItem { Caption = "Dashboard", Id = 42 };
            btnDashboard.ItemClick += BtnDashboard_ItemClick;
            
            btnAIRecommendations = new BarButtonItem { Caption = "AI Önerileri", Id = 43 };
            btnAIRecommendations.ItemClick += BtnAIRecommendations_ItemClick;
            
            // Add all items to ribbon
            ribbonControl.Items.AddRange(new BarItem[] {
                btnProfile, btnNotifications, btnLogout,
                btnViewAppointments, btnRequestAppointment, btnManageAppointments, btnManageSlots,
                btnViewDietPlan, btnCreateDietPlan, btnManagePlans, btnRequestChange,
                btnDailyLog, btnAddMeal, btnViewProgress,
                btnMealTracking, btnExerciseTracking, btnDashboard, btnAIRecommendations
            });
            
            // Create groups and add buttons - Home Page
            groupProfile = new RibbonPageGroup("Kullanýcý");
            groupProfile.ItemLinks.Add(btnProfile);
            groupProfile.ItemLinks.Add(btnNotifications);
            groupProfile.ItemLinks.Add(btnLogout);
            pageHome.Groups.Add(groupProfile);
            
            // Appointments Page
            if (pageAppointments != null)
            {
                groupAppointmentActions = new RibbonPageGroup("Randevu Ýþlemleri");
                groupAppointmentActions.ItemLinks.Add(btnViewAppointments);
                
                if (_isPatient)
                {
                    groupAppointmentActions.ItemLinks.Add(btnRequestAppointment);
                }
                
                if (_isDietitian)
                {
                    groupAppointmentActions.ItemLinks.Add(btnManageAppointments);
                    groupAppointmentActions.ItemLinks.Add(btnManageSlots);
                }
                
                pageAppointments.Groups.Add(groupAppointmentActions);
            }
            
            // Diet Plan Page
            if (pageDietPlan != null)
            {
                groupDietPlanActions = new RibbonPageGroup("Diyet Planý Ýþlemleri");
                
                if (_isPatient)
                {
                    groupDietPlanActions.ItemLinks.Add(btnViewDietPlan);
                    groupDietPlanActions.ItemLinks.Add(btnRequestChange);
                }
                
                if (_isDietitian)
                {
                    groupDietPlanActions.ItemLinks.Add(btnCreateDietPlan);
                    groupDietPlanActions.ItemLinks.Add(btnManagePlans);
                }
                
                pageDietPlan.Groups.Add(groupDietPlanActions);
            }
            
            // Daily Log Page
            if (pageDailyLog != null)
            {
                groupDailyLogActions = new RibbonPageGroup("Günlük Takip");
                groupDailyLogActions.ItemLinks.Add(btnDailyLog);
                groupDailyLogActions.ItemLinks.Add(btnAddMeal);
                groupDailyLogActions.ItemLinks.Add(btnViewProgress);
                pageDailyLog.Groups.Add(groupDailyLogActions);
            }
            
            // Original pages
            groupMealActions = new RibbonPageGroup("Ýþlemler");
            groupMealActions.ItemLinks.Add(btnMealTracking);
            pageMeals.Groups.Add(groupMealActions);
            
            groupExerciseActions = new RibbonPageGroup("Ýþlemler");
            groupExerciseActions.ItemLinks.Add(btnExerciseTracking);
            pageExercise.Groups.Add(groupExerciseActions);
            
            groupReports = new RibbonPageGroup("Görünümler");
            groupReports.ItemLinks.Add(btnDashboard);
            groupReports.ItemLinks.Add(btnAIRecommendations);
            pageReports.Groups.Add(groupReports);
        }

        private void LoadWelcomePanel()
        {
            var panel = new DevExpress.XtraEditors.PanelControl
            {
                Dock = DockStyle.Fill
            };
            
            string roleText = _isDietitian ? "Diyetisyen" : _isPatient ? "Hasta" : "Kullanýcý";
            
            var welcomeLabel = new DevExpress.XtraEditors.LabelControl
            {
                Text = $"Hoþ Geldiniz, {SessionManager.CurrentUsername}!\nRol: {roleText}",
                Appearance = { Font = new System.Drawing.Font("Segoe UI", 20, System.Drawing.FontStyle.Bold) },
                Location = new System.Drawing.Point(50, 50),
                AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None,
                Size = new System.Drawing.Size(600, 80)
            };
            
            panel.Controls.Add(welcomeLabel);
            this.Controls.Add(panel);
            panel.BringToFront();
        }

        // Home buttons
        private void BtnProfile_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Open patient profile form
            if (_isPatient)
            {
                using (var form = new PatientProfileForm())
                {
                    form.ShowDialog();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Profil formu yakýnda eklenecek", "Bilgi");
            }
        }

        private void BtnNotifications_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new NotificationCenterForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnLogout_ItemClick(object sender, ItemClickEventArgs e)
        {
            var result = DevExpress.XtraEditors.XtraMessageBox.Show(
                "Çýkýþ yapmak istediðinize emin misiniz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
                
            if (result == DialogResult.Yes)
            {
                SessionManager.Logout();
                this.Close();
            }
        }

        // Appointment buttons
        private void BtnViewAppointments_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new AppointmentManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnRequestAppointment_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new AppointmentManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnManageAppointments_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new AppointmentManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnManageSlots_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new AppointmentManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        // Diet Plan buttons
        private void BtnViewDietPlan_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DietPlanManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnCreateDietPlan_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DietPlanManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnManagePlans_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DietPlanManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnRequestChange_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DietPlanManagementForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        // Daily Log buttons
        private void BtnDailyLog_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DailyLogForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnAddMeal_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new AddMealForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnViewProgress_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DashboardForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        // Original buttons
        private void BtnMealTracking_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new MealTrackingForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnExerciseTracking_ItemClick(object sender, ItemClickEventArgs e)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show("Egzersiz takibi formu yakýnda eklenecek", "Bilgi");
        }

        private void BtnDashboard_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new DashboardForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void BtnAIRecommendations_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                var form = new AIRecommendationForm();
                form.MdiParent = this;
                form.Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"Form açýlýrken hata: {ex.Message}", "Hata");
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
