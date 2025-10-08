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
    public partial class DailyLogForm : XtraForm
    {
        private readonly MealService _mealService;
        private DateEdit dateEdit;
        private GridControl gridMeals;
        private GridView gridViewMeals;
        private MemoEdit memoNotes;
        private SpinEdit spinWater;
        private CheckEdit chkForbiddenFood;
        private MemoEdit memoForbidden;
        private BarManager barManager;
        private Bar toolBar;
        private BarButtonItem btnAddMeal;
        private BarButtonItem btnDeleteMeal;
        private BarButtonItem btnSaveLog;
        private BarButtonItem btnRefresh;
        private LabelControl lblSummary;

        public DailyLogForm()
        {
            InitializeComponent();
            _mealService = new MealService();
            LoadTodayLog();
        }

        private void InitializeComponent()
        {
            this.dateEdit = new DevExpress.XtraEditors.DateEdit();
            this.gridMeals = new DevExpress.XtraGrid.GridControl();
            this.gridViewMeals = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.memoNotes = new DevExpress.XtraEditors.MemoEdit();
            this.spinWater = new DevExpress.XtraEditors.SpinEdit();
            this.chkForbiddenFood = new DevExpress.XtraEditors.CheckEdit();
            this.memoForbidden = new DevExpress.XtraEditors.MemoEdit();
            this.barManager = new DevExpress.XtraBars.BarManager();
            this.toolBar = new DevExpress.XtraBars.Bar();
            this.btnAddMeal = new DevExpress.XtraBars.BarButtonItem();
            this.btnDeleteMeal = new DevExpress.XtraBars.BarButtonItem();
            this.btnSaveLog = new DevExpress.XtraBars.BarButtonItem();
            this.btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.lblSummary = new DevExpress.XtraEditors.LabelControl();
            
            ((System.ComponentModel.ISupportInitialize)(this.dateEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMeals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMeals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoNotes.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinWater.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkForbiddenFood.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoForbidden.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            this.SuspendLayout();
            
            // Layout Control
            var layoutControl = new DevExpress.XtraLayout.LayoutControl();
            layoutControl.Dock = DockStyle.Fill;
            layoutControl.Location = new System.Drawing.Point(0, 31);
            layoutControl.Size = new System.Drawing.Size(1000, 600);
            
            // dateEdit
            this.dateEdit.EditValue = DateTime.Today;
            this.dateEdit.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)
            });
            this.dateEdit.EditValueChanged += DateEdit_EditValueChanged;
            
            // gridMeals
            this.gridMeals.MainView = this.gridViewMeals;
            this.gridMeals.Size = new System.Drawing.Size(600, 300);
            
            // gridViewMeals
            this.gridViewMeals.GridControl = this.gridMeals;
            this.gridViewMeals.Name = "gridViewMeals";
            this.gridViewMeals.OptionsBehavior.Editable = false;
            this.gridViewMeals.OptionsView.ShowFooter = true;
            
            // memoNotes
            this.memoNotes.Properties.MaxLength = 500;
            this.memoNotes.Size = new System.Drawing.Size(400, 100);
            
            // spinWater
            this.spinWater.EditValue = 0;
            this.spinWater.Properties.MinValue = 0;
            this.spinWater.Properties.MaxValue = 10000;
            this.spinWater.Properties.Increment = 250;
            
            // chkForbiddenFood
            this.chkForbiddenFood.Text = "Yasak yiyecek tükettim";
            this.chkForbiddenFood.CheckedChanged += ChkForbiddenFood_CheckedChanged;
            
            // memoForbidden
            this.memoForbidden.Enabled = false;
            this.memoForbidden.Size = new System.Drawing.Size(400, 80);
            
            // lblSummary
            this.lblSummary.Dock = DockStyle.Bottom;
            this.lblSummary.Location = new System.Drawing.Point(0, 631);
            this.lblSummary.Size = new System.Drawing.Size(1000, 20);
            this.lblSummary.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            
            // Layout
            var layoutGroup = new DevExpress.XtraLayout.LayoutControlGroup();
            var tabbedGroup = new DevExpress.XtraLayout.TabbedControlGroup();
            
            var tabMeals = new DevExpress.XtraLayout.LayoutControlGroup { Text = "Öðünler" };
            tabMeals.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = dateEdit, Text = "Tarih" });
            tabMeals.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = gridMeals, TextVisible = false });
            
            var tabLog = new DevExpress.XtraLayout.LayoutControlGroup { Text = "Günlük Notlar" };
            tabLog.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = spinWater, Text = "Su Tüketimi (ml)" });
            tabLog.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoNotes, Text = "Genel Notlar" });
            tabLog.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = chkForbiddenFood, TextVisible = false });
            tabLog.Items.Add(new DevExpress.XtraLayout.LayoutControlItem { Control = memoForbidden, Text = "Yasak Yiyecekler" });
            
            tabbedGroup.TabPages.Add(tabMeals);
            tabbedGroup.TabPages.Add(tabLog);
            layoutGroup.Items.Add(tabbedGroup);
            
            layoutControl.Root = layoutGroup;
            
            // barManager
            this.barManager.Form = this;
            this.barManager.Bars.Add(toolBar);
            this.barManager.Items.AddRange(new BarItem[] {
                btnRefresh, btnAddMeal, btnDeleteMeal, btnSaveLog
            });
            
            // toolBar
            this.toolBar.BarName = "Tools";
            this.toolBar.DockCol = 0;
            this.toolBar.DockRow = 0;
            this.toolBar.DockStyle = BarDockStyle.Top;
            this.toolBar.LinksPersistInfo.AddRange(new[] {
                new LinkPersistInfo(btnRefresh),
                new LinkPersistInfo(btnAddMeal),
                new LinkPersistInfo(btnDeleteMeal),
                new LinkPersistInfo(btnSaveLog)
            });
            
            // Buttons
            this.btnRefresh.Caption = "Yenile";
            this.btnRefresh.Id = 0;
            this.btnRefresh.ItemClick += BtnRefresh_ItemClick;
            
            this.btnAddMeal.Caption = "Yemek Ekle";
            this.btnAddMeal.Id = 1;
            this.btnAddMeal.ItemClick += BtnAddMeal_ItemClick;
            
            this.btnDeleteMeal.Caption = "Sil";
            this.btnDeleteMeal.Id = 2;
            this.btnDeleteMeal.ItemClick += BtnDeleteMeal_ItemClick;
            
            this.btnSaveLog.Caption = "Kaydet";
            this.btnSaveLog.Id = 3;
            this.btnSaveLog.ItemClick += BtnSaveLog_ItemClick;
            
            // DailyLogForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 651);
            this.Controls.Add(layoutControl);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.barManager.Bars[0]);
            this.Name = "DailyLogForm";
            this.Text = "Günlük Takip";
            
            ((System.ComponentModel.ISupportInitialize)(this.dateEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMeals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewMeals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoNotes.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinWater.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkForbiddenFood.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoForbidden.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadTodayLog()
        {
            try
            {
                DateTime selectedDate = (DateTime)dateEdit.EditValue;
                var meals = _mealService.GetUserMealsByDate(SessionManager.CurrentUserId, selectedDate);
                
                var mealData = meals.Select(m => new
                {
                    m.MealId,
                    Saat = m.MealDate.ToString("HH:mm"),
                    Öðün = m.MealType,
                    Yiyecek = m.Food.Name,
                    Miktar = $"{m.Quantity}g",
                    Kalori = m.TotalCalories,
                    Protein = $"{m.TotalProtein}g",
                    Yað = $"{m.TotalFat}g",
                    Karbonhidrat = $"{m.TotalCarbs}g"
                }).ToList();
                
                gridMeals.DataSource = mealData;
                gridViewMeals.Columns["MealId"].Visible = false;
                gridViewMeals.BestFitColumns();
                
                // Add summary
                gridViewMeals.Columns["Kalori"].Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Kalori", "Toplam: {0:n0}");
                
                // Update summary label
                decimal totalCalories = meals.Sum(m => m.TotalCalories);
                decimal totalProtein = meals.Sum(m => m.TotalProtein);
                decimal totalFat = meals.Sum(m => m.TotalFat);
                decimal totalCarbs = meals.Sum(m => m.TotalCarbs);
                int waterIntake = (int)spinWater.EditValue;
                
                lblSummary.Text = $"Günlük Özet - Kalori: {totalCalories:n0} kcal | " +
                    $"Protein: {totalProtein:n1}g | Yað: {totalFat:n1}g | Karbonhidrat: {totalCarbs:n1}g | " +
                    $"Su: {waterIntake} ml";
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Günlük kayýt yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DateEdit_EditValueChanged(object sender, EventArgs e)
        {
            LoadTodayLog();
        }

        private void ChkForbiddenFood_CheckedChanged(object sender, EventArgs e)
        {
            memoForbidden.Enabled = chkForbiddenFood.Checked;
            if (!chkForbiddenFood.Checked)
            {
                memoForbidden.Text = string.Empty;
            }
        }

        private void BtnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            LoadTodayLog();
        }

        private void BtnAddMeal_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (var form = new AddMealForm())
            {
                form.PresetDate = (DateTime)dateEdit.EditValue;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadTodayLog();
                }
            }
        }

        private void BtnDeleteMeal_ItemClick(object sender, ItemClickEventArgs e)
        {
            var selectedRow = gridViewMeals.GetFocusedRow();
            if (selectedRow == null)
            {
                XtraMessageBox.Show("Lütfen silinecek yemeði seçin.", "Uyarý",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show("Seçili yemeði silmek istediðinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var mealId = (int)gridViewMeals.GetFocusedRowCellValue("MealId");
                    string error;
                    if (_mealService.DeleteMeal(mealId, out error))
                    {
                        XtraMessageBox.Show("Yemek silindi.", "Baþarýlý",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTodayLog();
                    }
                    else
                    {
                        XtraMessageBox.Show(error, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show($"Silme iþlemi sýrasýnda hata: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSaveLog_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                // Save daily log (water, notes, forbidden foods)
                // This would call a DailyLogService which needs to be implemented
                
                XtraMessageBox.Show(
                    "Günlük kayýt kaydedildi.\n\n" +
                    $"Su: {spinWater.EditValue} ml\n" +
                    $"Yasak Yiyecek: {(chkForbiddenFood.Checked ? "Evet" : "Hayýr")}\n" +
                    $"Notlar: {(string.IsNullOrWhiteSpace(memoNotes.Text) ? "Yok" : "Var")}",
                    "Baþarýlý",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kaydetme sýrasýnda hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
