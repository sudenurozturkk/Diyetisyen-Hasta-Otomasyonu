using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraBars;
using HealthDietAutomation.BLL;
using HealthDietAutomation.BLL.Services;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.UI.Forms
{
    public partial class DietPlanManagementForm : XtraForm
    {
        private readonly DietPlanService _dietPlanService;
        private readonly MealService _mealService;
        private GridControl gridControl;
        private GridView gridView;
        private BarManager barManager;
        private Bar toolBar;
        private BarButtonItem btnRefresh;
        private BarButtonItem btnCreatePlan;
        private BarButtonItem btnAddMeal;
        private BarButtonItem btnEditMeal;
        private BarButtonItem btnDeleteMeal;
        private BarButtonItem btnRequestChange;
        private BarButtonItem btnViewModifications;
        private LabelControl lblPlanInfo;
        private bool _isDietitian;
        private int? _currentPlanId;

        public DietPlanManagementForm()
        {
            InitializeComponent();
            _dietPlanService = new DietPlanService();
            _mealService = new MealService();
            _isDietitian = SessionManager.CurrentUserRole == "Dietitian";
            
            LoadDietPlans();
        }

        private void InitializeComponent()
        {
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.barManager = new DevExpress.XtraBars.BarManager();
            this.toolBar = new DevExpress.XtraBars.Bar();
            this.btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.btnCreatePlan = new DevExpress.XtraBars.BarButtonItem();
            this.btnAddMeal = new DevExpress.XtraBars.BarButtonItem();
            this.btnEditMeal = new DevExpress.XtraBars.BarButtonItem();
            this.btnDeleteMeal = new DevExpress.XtraBars.BarButtonItem();
            this.btnRequestChange = new DevExpress.XtraBars.BarButtonItem();
            this.btnViewModifications = new DevExpress.XtraBars.BarButtonItem();
            this.lblPlanInfo = new DevExpress.XtraEditors.LabelControl();
            
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            this.SuspendLayout();
            
            // gridControl
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.Location = new System.Drawing.Point(0, 31);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Name = "gridControl";
            this.gridControl.Size = new System.Drawing.Size(1000, 550);
            
            // gridView
            this.gridView.GridControl = this.gridControl;
            this.gridView.Name = "gridView";
            this.gridView.OptionsBehavior.Editable = false;
            this.gridView.OptionsView.ShowGroupPanel = true;
            this.gridView.OptionsView.ShowFooter = true;
            
            // barManager
            this.barManager.Form = this;
            this.barManager.Bars.Add(toolBar);
            this.barManager.Items.AddRange(new BarItem[] {
                btnRefresh, btnCreatePlan, btnAddMeal, btnEditMeal, 
                btnDeleteMeal, btnRequestChange, btnViewModifications
            });
            
            // toolBar
            this.toolBar.BarName = "Tools";
            this.toolBar.DockCol = 0;
            this.toolBar.DockRow = 0;
            this.toolBar.DockStyle = BarDockStyle.Top;
            this.toolBar.LinksPersistInfo.AddRange(new[] {
                new LinkPersistInfo(btnRefresh),
                new LinkPersistInfo(btnCreatePlan, _isDietitian),
                new LinkPersistInfo(btnAddMeal, _isDietitian),
                new LinkPersistInfo(btnEditMeal, _isDietitian),
                new LinkPersistInfo(btnDeleteMeal, _isDietitian),
                new LinkPersistInfo(btnRequestChange, !_isDietitian),
                new LinkPersistInfo(btnViewModifications, _isDietitian)
            });
            
            // Buttons
            this.btnRefresh.Caption = "Yenile";
            this.btnRefresh.Id = 0;
            this.btnRefresh.ItemClick += BtnRefresh_ItemClick;
            
            this.btnCreatePlan.Caption = "Yeni Plan Oluþtur";
            this.btnCreatePlan.Id = 1;
            this.btnCreatePlan.ItemClick += BtnCreatePlan_ItemClick;
            
            this.btnAddMeal.Caption = "Öðün Ekle";
            this.btnAddMeal.Id = 2;
            this.btnAddMeal.ItemClick += BtnAddMeal_ItemClick;
            
            this.btnEditMeal.Caption = "Düzenle";
            this.btnEditMeal.Id = 3;
            this.btnEditMeal.ItemClick += BtnEditMeal_ItemClick;
            
            this.btnDeleteMeal.Caption = "Sil";
            this.btnDeleteMeal.Id = 4;
            this.btnDeleteMeal.ItemClick += BtnDeleteMeal_ItemClick;
            
            this.btnRequestChange.Caption = "Deðiþiklik Talep Et";
            this.btnRequestChange.Id = 5;
            this.btnRequestChange.ItemClick += BtnRequestChange_ItemClick;
            
            this.btnViewModifications.Caption = "Deðiþiklik Talepleri";
            this.btnViewModifications.Id = 6;
            this.btnViewModifications.ItemClick += BtnViewModifications_ItemClick;
            
            // lblPlanInfo
            this.lblPlanInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblPlanInfo.Location = new System.Drawing.Point(0, 581);
            this.lblPlanInfo.Name = "lblPlanInfo";
            this.lblPlanInfo.Size = new System.Drawing.Size(1000, 50);
            this.lblPlanInfo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblPlanInfo.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            
            // DietPlanManagementForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 631);
            this.Controls.Add(this.gridControl);
            this.Controls.Add(this.lblPlanInfo);
            this.Controls.Add(this.barManager.Bars[0]);
            this.Name = "DietPlanManagementForm";
            this.Text = "Diyet Planý Yönetimi";
            
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadDietPlans()
        {
            try
            {
                if (_isDietitian)
                {
                    // Dietitian: Show plans for selected patient (for demo, show all)
                    var plans = _dietPlanService.GetDietitianPlans(SessionManager.CurrentUserId);
                    // Show plan selector
                    lblPlanInfo.Text = $"Toplam {plans.Count} plan bulundu. Detaylarý görüntülemek için bir plan seçin.";
                }
                else
                {
                    // Patient: Show active plan meals
                    var activePlan = _dietPlanService.GetActivePlanForPatient(SessionManager.CurrentUserId);
                    
                    if (activePlan != null)
                    {
                        _currentPlanId = activePlan.PlanId;
                        var meals = _dietPlanService.GetPlanMeals(activePlan.PlanId);
                        
                        // Prepare data for grid
                        var mealData = meals.Select(m => new
                        {
                            m.MealId,
                            Gün = GetDayName(m.DayOfWeek),
                            Öðün = m.MealType,
                            Saat = m.MealTime.ToString(@"hh\:mm"),
                            Yiyecek = m.Food.Name,
                            Miktar = $"{m.Quantity}g",
                            Kalori = m.TotalCalories,
                            Protein = $"{m.TotalProtein}g",
                            Yað = $"{m.TotalFat}g",
                            Karbonhidrat = $"{m.TotalCarbs}g",
                            Notlar = m.Notes,
                            Durum = m.Status == "Active" ? "Aktif" : 
                                    m.Status == "Completed" ? "Tamamlandý" : "Beklemede"
                        }).ToList();
                        
                        gridControl.DataSource = mealData;
                        
                        // Configure columns
                        gridView.Columns["MealId"].Visible = false;
                        gridView.BestFitColumns();
                        
                        // Add summary
                        gridView.Columns["Kalori"].Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Kalori", "Toplam: {0:n0}");
                        
                        lblPlanInfo.Text = $"Plan: {activePlan.PlanName} | " +
                            $"Tarih: {activePlan.StartDate:dd.MM.yyyy} - {activePlan.EndDate:dd.MM.yyyy} | " +
                            $"Hedef Kalori: {activePlan.TargetCalories} kcal";
                    }
                    else
                    {
                        gridControl.DataSource = null;
                        lblPlanInfo.Text = "Henüz aktif bir diyet planýnýz bulunmuyor. Diyetisyeninizle görüþün.";
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Plan yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetDayName(int dayOfWeek)
        {
            string[] days = { "Pazar", "Pazartesi", "Salý", "Çarþamba", "Perþembe", "Cuma", "Cumartesi" };
            return dayOfWeek >= 0 && dayOfWeek < 7 ? days[dayOfWeek] : dayOfWeek.ToString();
        }

        private void BtnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadDietPlans();
        }

        private void BtnCreatePlan_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (var form = new CreateDietPlanForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDietPlans();
                    XtraMessageBox.Show("Diyet planý oluþturuldu.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnAddMeal_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!_currentPlanId.HasValue)
            {
                XtraMessageBox.Show("Lütfen önce bir plan seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new AddMealToPlanForm(_currentPlanId.Value))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDietPlans();
                }
            }
        }

        private void BtnEditMeal_ItemClick(object sender, ItemClickEventArgs e)
        {
            XtraMessageBox.Show("Öðün düzenleme özelliði yakýnda eklenecek.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteMeal_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridView.GetFocusedRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen silinecek öðünü seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili öðünü silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Delete meal logic here
                LoadDietPlans();
            }
        }

        private void BtnRequestChange_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridView.GetFocusedRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen deðiþiklik talep edeceðiniz öðünü seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new RequestModificationForm(_currentPlanId.Value))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    XtraMessageBox.Show("Deðiþiklik talebiniz diyetisyeninize iletildi.", "Baþarýlý",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnViewModifications_ItemClick(object sender, ItemClickEventArgs e)
        {
            var modifications = _dietPlanService.GetPendingModifications(SessionManager.CurrentUserId);
            
            if (modifications.Count == 0)
            {
                XtraMessageBox.Show("Bekleyen deðiþiklik talebi bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new ModificationRequestsForm(modifications))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadDietPlans();
                }
            }
        }
    }

    // Helper form for creating diet plan
    public partial class CreateDietPlanForm : XtraForm
    {
        private readonly DietPlanService _dietPlanService;
        private LookUpEdit lookUpPatient;
        private TextEdit txtPlanName;
        private DateEdit dateStart;
        private DateEdit dateEnd;
        private SpinEdit spinTargetCalories;
        private MemoEdit memoDescription;
        private MemoEdit memoGoals;
        private MemoEdit memoRestrictions;
        private SimpleButton btnSave;

        public CreateDietPlanForm()
        {
            InitializeComponent();
            _dietPlanService = new DietPlanService();
            LoadPatients();
        }

        private void InitializeComponent()
        {
            var layoutControl = new DevExpress.XtraLayout.LayoutControl();
            layoutControl.Dock = DockStyle.Fill;
            
            this.lookUpPatient = new LookUpEdit();
            this.txtPlanName = new TextEdit();
            this.dateStart = new DateEdit { EditValue = DateTime.Today };
            this.dateEnd = new DateEdit { EditValue = DateTime.Today.AddDays(30) };
            this.spinTargetCalories = new SpinEdit { EditValue = 1600, Properties = { MinValue = 1000, MaxValue = 5000, Increment = 100 } };
            this.memoDescription = new MemoEdit { Height = 60 };
            this.memoGoals = new MemoEdit { Height = 60 };
            this.memoRestrictions = new MemoEdit { Height = 60 };
            this.btnSave = new SimpleButton { Text = "Plan Oluþtur" };
            this.btnSave.Click += BtnSave_Click;
            
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = lookUpPatient, Text = "Hasta" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = txtPlanName, Text = "Plan Adý" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = dateStart, Text = "Baþlangýç" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = dateEnd, Text = "Bitiþ" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = spinTargetCalories, Text = "Hedef Kalori" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoDescription, Text = "Açýklama" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoGoals, Text = "Hedefler" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoRestrictions, Text = "Kýsýtlamalar" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnSave, TextVisible = false });
            
            layoutControl.Root = layoutGroup;
            this.Controls.Add(layoutControl);
            
            this.Text = "Yeni Diyet Planý Oluþtur";
            this.Size = new System.Drawing.Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadPatients()
        {
            // Load patients (placeholder)
            lookUpPatient.Properties.DataSource = new List<object> 
            { 
                new { Id = 1, Name = "Zeynep Kaya" },
                new { Id = 3, Name = "Ali Öztürk" }
            };
            lookUpPatient.Properties.DisplayMember = "Name";
            lookUpPatient.Properties.ValueMember = "Id";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (lookUpPatient.EditValue == null || string.IsNullOrWhiteSpace(txtPlanName.Text))
            {
                XtraMessageBox.Show("Lütfen gerekli alanlarý doldurun.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int planId;
            string error;
            
            if (_dietPlanService.CreateDietPlan(
                SessionManager.CurrentUserId,
                (int)lookUpPatient.EditValue,
                txtPlanName.Text,
                (DateTime)dateStart.EditValue,
                (DateTime)dateEnd.EditValue,
                (int)spinTargetCalories.EditValue,
                memoDescription.Text,
                memoGoals.Text,
                memoRestrictions.Text,
                out planId,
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

    // Helper form for adding meal to plan
    public partial class AddMealToPlanForm : XtraForm
    {
        private readonly DietPlanService _dietPlanService;
        private readonly MealService _mealService;
        private readonly int _planId;
        private SpinEdit spinDay;
        private LookUpEdit lookUpMealType;
        private TimeEdit timeEdit;
        private LookUpEdit lookUpFood;
        private SpinEdit spinQuantity;
        private MemoEdit memoNotes;
        private SimpleButton btnAdd;

        public AddMealToPlanForm(int planId)
        {
            _planId = planId;
            InitializeComponent();
            _dietPlanService = new DietPlanService();
            _mealService = new MealService();
            LoadFoods();
        }

        private void InitializeComponent()
        {
            var layoutControl = new DevExpress.XtraLayout.LayoutControl();
            layoutControl.Dock = DockStyle.Fill;
            
            this.spinDay = new SpinEdit { EditValue = 1, Properties = { MinValue = 0, MaxValue = 6 } };
            this.lookUpMealType = new LookUpEdit();
            this.lookUpMealType.Properties.Items.AddRange(new[] { "Kahvaltý", "Ara Öðün 1", "Öðle", "Ara Öðün 2", "Akþam", "Gece Atýþtýrma" });
            this.lookUpMealType.EditValue = "Kahvaltý";
            
            this.timeEdit = new TimeEdit { EditValue = new TimeSpan(8, 0, 0) };
            this.lookUpFood = new LookUpEdit();
            this.spinQuantity = new SpinEdit { EditValue = 100, Properties = { MinValue = 1, MaxValue = 1000 } };
            this.memoNotes = new MemoEdit { Height = 60 };
            this.btnAdd = new SimpleButton { Text = "Ekle" };
            this.btnAdd.Click += BtnAdd_Click;
            
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = spinDay, Text = "Gün (0-6)" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = lookUpMealType, Text = "Öðün Tipi" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = timeEdit, Text = "Saat" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = lookUpFood, Text = "Yiyecek" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = spinQuantity, Text = "Miktar (g)" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoNotes, Text = "Notlar" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnAdd, TextVisible = false });
            
            layoutControl.Root = layoutGroup;
            this.Controls.Add(layoutControl);
            
            this.Text = "Plana Öðün Ekle";
            this.Size = new System.Drawing.Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadFoods()
        {
            var foods = _mealService.GetAllFoods();
            lookUpFood.Properties.DataSource = foods;
            lookUpFood.Properties.DisplayMember = "Name";
            lookUpFood.Properties.ValueMember = "FoodId";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (lookUpFood.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen yiyecek seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string error;
            if (_dietPlanService.AddMealToPlan(
                _planId,
                (int)spinDay.EditValue,
                lookUpMealType.EditValue.ToString(),
                (TimeSpan)timeEdit.EditValue,
                (int)lookUpFood.EditValue,
                (int)spinQuantity.EditValue,
                memoNotes.Text,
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

    // Request modification form
    public partial class RequestModificationForm : XtraForm
    {
        private readonly DietPlanService _dietPlanService;
        private readonly int _planId;
        private LookUpEdit lookUpReason;
        private MemoEdit memoSuggestion;
        private SimpleButton btnSubmit;

        public RequestModificationForm(int planId)
        {
            _planId = planId;
            InitializeComponent();
            _dietPlanService = new DietPlanService();
        }

        private void InitializeComponent()
        {
            var layoutControl = new DevExpress.XtraLayout.LayoutControl();
            layoutControl.Dock = DockStyle.Fill;
            
            this.lookUpReason = new LookUpEdit();
            this.lookUpReason.Properties.Items.AddRange(new[] { 
                "Alerjim var", 
                "Sevmiyorum", 
                "Bulamýyorum", 
                "Diðer" 
            });
            this.lookUpReason.EditValue = "Sevmiyorum";
            
            this.memoSuggestion = new MemoEdit { Height = 100 };
            this.btnSubmit = new SimpleButton { Text = "Talep Gönder" };
            this.btnSubmit.Click += BtnSubmit_Click;
            
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = lookUpReason, Text = "Sebep" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoSuggestion, Text = "Öneriniz" });
            layoutGroup.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = btnSubmit, TextVisible = false });
            
            layoutControl.Root = layoutGroup;
            this.Controls.Add(layoutControl);
            
            this.Text = "Deðiþiklik Talep Et";
            this.Size = new System.Drawing.Size(500, 300);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string error;
            if (_dietPlanService.RequestModification(
                SessionManager.CurrentUserId,
                _planId,
                0, // mealId placeholder
                lookUpReason.EditValue.ToString(),
                lookUpReason.EditValue.ToString(),
                memoSuggestion.Text,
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

    // Modifications view form
    public partial class ModificationRequestsForm : XtraForm
    {
        private readonly List<PlanModificationRequest> _modifications;
        private GridControl gridControl;
        private GridView gridView;

        public ModificationRequestsForm(List<PlanModificationRequest> modifications)
        {
            _modifications = modifications;
            InitializeComponent();
            LoadModifications();
        }

        private void InitializeComponent()
        {
            this.gridControl = new GridControl();
            this.gridView = new GridView();
            this.gridControl.Dock = DockStyle.Fill;
            this.gridControl.MainView = this.gridView;
            this.gridView.GridControl = this.gridControl;
            this.gridView.OptionsBehavior.Editable = false;
            
            this.Controls.Add(this.gridControl);
            this.Text = "Deðiþiklik Talepleri";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void LoadModifications()
        {
            var data = _modifications.Select(m => new
            {
                m.RequestId,
                Hasta = m.Patient.Username,
                Sebep = m.RequestType,
                Öneri = m.Suggestion,
                Durum = m.Status,
                Tarih = m.RequestDate.ToString("dd.MM.yyyy")
            }).ToList();
            
            gridControl.DataSource = data;
            gridView.BestFitColumns();
        }
    }
}
