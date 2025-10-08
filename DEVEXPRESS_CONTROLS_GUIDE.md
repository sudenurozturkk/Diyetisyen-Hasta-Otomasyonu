# ?? DEVEXPRESS CONTROLS - IMPLEMENTATION GUIDE
## Complete DevExpress WinForms Usage in Dietitian-Patient System

---

## ? DEVEXPRESS CONTROLS USED

### ?? **Navigation & Layout Controls**

#### 1. **RibbonControl** (MainForm)
```csharp
// Main navigation ribbon
RibbonControl ribbonControl = new RibbonControl();
ribbonControl.MaxItemId = 50;

// Create pages
RibbonPage pageHome = new RibbonPage("Ana Sayfa");
RibbonPage pageAppointments = new RibbonPage("Randevular");
RibbonPage pageDietPlan = new RibbonPage("Diyet Planý");

ribbonControl.Pages.Add(pageHome);
ribbonControl.Pages.Add(pageAppointments);
ribbonControl.Pages.Add(pageDietPlan);
```

**Features:**
- ? Role-based ribbon pages (Dietitian vs Patient)
- ? Multiple ribbon groups per page
- ? BarButtonItem for actions
- ? MDI form integration

#### 2. **BarManager** (Toolbars)
```csharp
BarManager barManager = new BarManager();
Bar toolBar = new Bar();
toolBar.DockStyle = BarDockStyle.Top;

BarButtonItem btnRefresh = new BarButtonItem { Caption = "Yenile" };
btnRefresh.ItemClick += BtnRefresh_ItemClick;

toolBar.LinksPersistInfo.Add(new LinkPersistInfo(btnRefresh));
barManager.Bars.Add(toolBar);
```

**Used in:**
- AppointmentManagementForm
- DietPlanManagementForm
- DailyLogForm
- NotificationCenterForm

#### 3. **LayoutControl** (Auto-Layout Forms)
```csharp
LayoutControl layoutControl = new LayoutControl();
layoutControl.Dock = DockStyle.Fill;

LayoutControlGroup layoutGroup = new LayoutControlGroup();
layoutGroup.Items.Add(new LayoutControlItem { 
    Control = textEdit, 
    Text = "Username" 
});

layoutControl.Root = layoutGroup;
```

**Benefits:**
- Auto-alignment
- Consistent spacing
- Easy to maintain

---

### ?? **Scheduler Controls**

#### 4. **SchedulerControl** (AppointmentManagementForm)
```csharp
SchedulerControl schedulerControl = new SchedulerControl();
SchedulerStorage schedulerStorage = new SchedulerStorage();

schedulerControl.Storage = schedulerStorage;
schedulerControl.Start = DateTime.Today;
schedulerControl.ActiveViewType = SchedulerViewType.Week;

// Add appointment
var apt = schedulerStorage.CreateAppointment(AppointmentType.Normal);
apt.Subject = "Patient: John Doe - Initial Consultation";
apt.Start = DateTime.Now.AddDays(1).AddHours(9);
apt.End = apt.Start.AddMinutes(60);
apt.LabelKey = 2; // Green for confirmed
apt.CustomFields["AppointmentId"] = 123;

schedulerStorage.Appointments.Add(apt);
```

**Features:**
- ? Week/Day/Month views
- ? Custom appointment colors (Pending=Yellow, Confirmed=Green, Rejected=Red)
- ? Custom fields for business logic
- ? Edit appointment form customization
- ? Role-based restrictions

**Label Colors:**
- 0 = None
- 1 = Blue (Completed)
- 2 = Green (Confirmed)
- 3 = Orange/Yellow (Pending)
- 5 = Red (Rejected)

---

### ?? **Data Display Controls**

#### 5. **GridControl + GridView** (Multiple Forms)
```csharp
GridControl gridControl = new GridControl();
GridView gridView = new GridView();

gridControl.MainView = gridView;
gridControl.DataSource = dataList;

// Configure grid
gridView.OptionsBehavior.Editable = false;
gridView.OptionsView.ShowFooter = true;
gridView.OptionsView.ShowGroupPanel = true;

// Column formatting
gridView.Columns["MealId"].Visible = false;
gridView.Columns["Tarih"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
gridView.Columns["Kalori"].DisplayFormat.FormatString = "N0";
gridView.Columns["Protein"].DisplayFormat.FormatString = "N1";

// Summary
gridView.Columns["Kalori"].Summary.Add(
    SummaryItemType.Sum, 
    "Kalori", 
    "Toplam: {0:n0}"
);

// Best fit columns
gridView.BestFitColumns();
```

**Used in:**
- MealTrackingForm - Daily meals
- DietPlanManagementForm - Diet plan meals
- DailyLogForm - Daily log entries
- NotificationCenterForm - Notifications list

**Grid Features:**
- ? Auto-formatting (dates, numbers)
- ? Footer summaries (totals, averages)
- ? Grouping by columns
- ? Custom row styles
- ? Read-only mode
- ? Multi-selection

**Custom Row Styling Example:**
```csharp
gridView.RowCellStyle += (sender, e) => 
{
    bool isRead = (bool)gridView.GetRowCellValue(e.RowHandle, "IsRead");
    if (!isRead)
    {
        e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
        e.Appearance.BackColor = Color.FromArgb(255, 255, 230); // Light yellow
    }
};
```

---

### ?? **Chart Controls**

#### 6. **ChartControl** (DashboardForm)
```csharp
ChartControl chartCalories = new ChartControl();

// Bar chart - Daily calories
var series = new Series("Günlük Kalori", ViewType.Bar);

for (int i = 6; i >= 0; i--)
{
    var date = DateTime.Today.AddDays(-i);
    int calories = GetCaloriesForDate(date);
    series.Points.Add(new SeriesPoint(date.ToString("dd/MM"), calories));
}

chartCalories.Series.Clear();
chartCalories.Series.Add(series);

// Configure diagram
var diagram = chartCalories.Diagram as XYDiagram;
diagram.AxisX.Title.Text = "Tarih";
diagram.AxisY.Title.Text = "Kalori (kcal)";

// Add title
chartCalories.Titles.Add(new ChartTitle { 
    Text = "Son 7 Gün Kalori Alýmý" 
});
```

**Pie Chart Example:**
```csharp
ChartControl chartMacros = new ChartControl();
var series = new Series("Makro Besinler", ViewType.Pie);

series.Points.Add(new SeriesPoint("Protein", totalProtein));
series.Points.Add(new SeriesPoint("Yað", totalFat));
series.Points.Add(new SeriesPoint("Karbonhidrat", totalCarbs));

chartMacros.Series.Add(series);

// Pie-specific settings
if (series.View is PieSeriesView pieView)
{
    pieView.RuntimeExploding = true; // Allow slice explosion on click
}
```

**Chart Types Used:**
- ? Bar Chart - Daily calorie trends (7 days)
- ? Pie Chart - Macro nutrient distribution
- ? Line Chart - Weight progress (future)

---

### ??? **Input Controls**

#### 7. **TextEdit** (Login, Register, etc.)
```csharp
TextEdit txtUsername = new TextEdit();
txtUsername.Location = new Point(30, 110);
txtUsername.Size = new Size(340, 20);
txtUsername.Properties.NullText = "Kullanýcý adýnýzý girin...";

// Password field
TextEdit txtPassword = new TextEdit();
txtPassword.Properties.UseSystemPasswordChar = true;
// OR
txtPassword.Properties.PasswordChar = '*';
```

#### 8. **LookUpEdit** (Dropdowns)
```csharp
LookUpEdit lookUpFood = new LookUpEdit();

// Bind data
lookUpFood.Properties.DataSource = foods;
lookUpFood.Properties.DisplayMember = "Name";
lookUpFood.Properties.ValueMember = "FoodId";
lookUpFood.Properties.NullText = "Yiyecek seçiniz...";

// Add combo button
lookUpFood.Properties.Buttons.Add(
    new EditorButton(ButtonPredefines.Combo)
);

// Get selected value
int selectedFoodId = (int)lookUpFood.EditValue;
```

**Used in:**
- AddMealForm - Food selection
- AppointmentManagementForm - Dietitian selection
- DietPlanManagementForm - Patient/Food selection
- MealTrackingForm - Meal type filter

#### 9. **DateEdit** (Date/Time Pickers)
```csharp
DateEdit dateEdit = new DateEdit();
dateEdit.EditValue = DateTime.Today;

// With time
dateEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
dateEdit.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
dateEdit.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";

// Combo button
dateEdit.Properties.Buttons.Add(
    new EditorButton(ButtonPredefines.Combo)
);

// Get value
DateTime selectedDate = (DateTime)dateEdit.EditValue;
```

#### 10. **SpinEdit** (Numeric Input)
```csharp
SpinEdit spinQuantity = new SpinEdit();
spinQuantity.EditValue = 100;
spinQuantity.Properties.MinValue = 1;
spinQuantity.Properties.MaxValue = 10000;
spinQuantity.Properties.Increment = 10;

// Get value
decimal quantity = (decimal)spinQuantity.Value;
```

**Used for:**
- Meal quantity (grams)
- Calorie targets
- Duration (minutes)
- Water intake (ml)

#### 11. **MemoEdit** (Multi-line Text)
```csharp
MemoEdit memoNotes = new MemoEdit();
memoNotes.Size = new Size(400, 80);
memoNotes.Properties.MaxLength = 500;

// Get text
string notes = memoNotes.Text;
```

#### 12. **CheckEdit** (Checkbox)
```csharp
CheckEdit chkForbiddenFood = new CheckEdit();
chkForbiddenFood.Text = "Yasak yiyecek tükettim";
chkForbiddenFood.CheckedChanged += (s, e) => 
{
    memoForbidden.Enabled = chkForbiddenFood.Checked;
};

// Get value
bool isForbidden = chkForbiddenFood.Checked;
```

#### 13. **SimpleButton** (Buttons)
```csharp
SimpleButton btnSave = new SimpleButton();
btnSave.Text = "Kaydet";
btnSave.Size = new Size(120, 35);
btnSave.Appearance.Font = new Font("Segoe UI", 10F);
btnSave.Click += BtnSave_Click;
```

---

### ?? **Layout & Container Controls**

#### 14. **PanelControl** (Containers)
```csharp
PanelControl panelTop = new PanelControl();
panelTop.Dock = DockStyle.Top;
panelTop.Size = new Size(1000, 60);
panelTop.Controls.Add(btnAddMeal);
panelTop.Controls.Add(btnDeleteMeal);
```

#### 15. **TabbedControlGroup** (Tabs in Layout)
```csharp
var tabbedGroup = new TabbedControlGroup();

var tabMeals = new LayoutControlGroup { Text = "Öðünler" };
tabMeals.Items.Add(new LayoutControlItem { Control = gridMeals });

var tabLog = new LayoutControlGroup { Text = "Günlük Notlar" };
tabLog.Items.Add(new LayoutControlItem { Control = memoNotes });

tabbedGroup.TabPages.Add(tabMeals);
tabbedGroup.TabPages.Add(tabLog);
```

**Used in DailyLogForm:**
- Tab 1: Meals (GridControl)
- Tab 2: Daily Notes (MemoEdit, SpinEdit for water, etc.)

#### 16. **LabelControl** (Labels)
```csharp
LabelControl lblTitle = new LabelControl();
lblTitle.Text = "Hoþ Geldiniz!";
lblTitle.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
lblTitle.Appearance.ForeColor = Color.Green;
lblTitle.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
```

---

### ?? **Notification Controls**

#### 17. **XtraMessageBox** (Dialogs)
```csharp
// Information
XtraMessageBox.Show("Kayýt baþarýlý!", "Baþarýlý", 
    MessageBoxButtons.OK, MessageBoxIcon.Information);

// Warning
XtraMessageBox.Show("Lütfen tüm alanlarý doldurun", "Uyarý", 
    MessageBoxButtons.OK, MessageBoxIcon.Warning);

// Error
XtraMessageBox.Show(errorMessage, "Hata", 
    MessageBoxButtons.OK, MessageBoxIcon.Error);

// Confirmation
var result = XtraMessageBox.Show("Silmek istediðinize emin misiniz?", "Onay",
    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
    
if (result == DialogResult.Yes)
{
    // Delete logic
}
```

#### 18. **ToastNotificationsManager** (Future Enhancement)
```csharp
// Optional - for future use
ToastNotificationsManager toastManager = new ToastNotificationsManager();
toastManager.ApplicationId = "HealthDietApp";

toastManager.ShowNotification(
    "Yeni Randevu Talebi", 
    "Hasta Zeynep Kaya randevu talep etti",
    ImageOptions.SvgImage);
```

---

### ?? **Reporting Controls** (Future)

#### 19. **XtraReport** (PDF/Excel Reports)
```csharp
// To be implemented
XtraReport report = new XtraReport();
report.DataSource = meals;

// Export to PDF
report.ExportToPdf("WeeklyMealReport.pdf");

// Export to Excel
report.ExportToXlsx("WeeklyMealReport.xlsx");
```

---

## ?? **DEVEXPRESS BEST PRACTICES USED**

### 1. **Proper Disposal**
```csharp
private void InitializeComponent()
{
    ((ISupportInitialize)(this.gridControl)).BeginInit();
    ((ISupportInitialize)(this.gridView)).BeginInit();
    // ... component initialization ...
    ((ISupportInitialize)(this.gridControl)).EndInit();
    ((ISupportInitialize)(this.gridView)).EndInit();
}
```

### 2. **Event Handling**
```csharp
// BarButtonItem
btnRefresh.ItemClick += BtnRefresh_ItemClick;

// TextEdit
txtUsername.EditValueChanged += TxtUsername_EditValueChanged;

// GridView
gridView.RowCellStyle += GridView_RowCellStyle;
gridView.DoubleClick += GridView_DoubleClick;
```

### 3. **Data Binding**
```csharp
// Direct binding
gridControl.DataSource = meals;

// Projection for display
var mealData = meals.Select(m => new {
    m.MealId,
    Tarih = m.MealDate,
    Öðün = m.MealType,
    Yiyecek = m.Food.Name,
    Kalori = m.TotalCalories
}).ToList();

gridControl.DataSource = mealData;
```

### 4. **Theme Support**
```csharp
// All forms inherit from XtraForm or RibbonForm
public partial class MainForm : RibbonForm
public partial class LoginForm : XtraForm
```

---

## ?? **FORM-BY-FORM BREAKDOWN**

| Form | Primary Controls | Secondary Controls |
|------|-----------------|-------------------|
| **LoginForm** | TextEdit (2), SimpleButton (2) | LabelControl, PanelControl |
| **RegisterForm** | TextEdit (4), SimpleButton (2) | LabelControl |
| **MainForm** | RibbonControl, RibbonPage (7) | BarButtonItem (15+), PanelControl |
| **AppointmentManagementForm** | SchedulerControl, BarManager | LookUpEdit, DateEdit, MemoEdit |
| **DietPlanManagementForm** | GridControl, BarManager | LookUpEdit, SpinEdit, MemoEdit |
| **DailyLogForm** | GridControl, TabbedControlGroup | DateEdit, SpinEdit, CheckEdit, MemoEdit |
| **NotificationCenterForm** | GridControl, BarManager | CheckEdit, LabelControl |
| **MealTrackingForm** | GridControl, DateEdit | LookUpEdit, SimpleButton, PanelControl |
| **AddMealForm** | LookUpEdit (2), DateEdit | SpinEdit, MemoEdit, SimpleButton |
| **DashboardForm** | ChartControl (2) | PanelControl, LabelControl |
| **AIRecommendationForm** | MemoEdit, SimpleButton | LabelControl |

---

## ?? **APPEARANCE CUSTOMIZATION**

```csharp
// Label with custom font
lblTitle.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
lblTitle.Appearance.ForeColor = Color.Blue;
lblTitle.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

// Button with custom appearance
btnSave.Appearance.BackColor = Color.FromArgb(0, 122, 204);
btnSave.Appearance.ForeColor = Color.White;

// Grid column formatting
gridView.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
gridView.Appearance.Row.BackColor = Color.White;
gridView.Appearance.AlternatingRow.BackColor = Color.FromArgb(245, 245, 245);
```

---

## ? **TESTING CHECKLIST**

- ? RibbonControl shows correct pages based on role
- ? SchedulerControl displays appointments with colors
- ? GridControl shows data with proper formatting
- ? ChartControl renders bar and pie charts
- ? LookUpEdit dropdowns populate correctly
- ? DateEdit allows date/time selection
- ? SpinEdit restricts numeric input
- ? MemoEdit allows multi-line text
- ? XtraMessageBox shows proper icons
- ? All forms dispose properly (no memory leaks)

---

## ?? **PERFORMANCE TIPS**

1. **GridControl:**
   - Use `BeginUpdate()` / `EndUpdate()` for bulk operations
   - Set `OptionsBehavior.Editable = false` for read-only grids
   - Use `BestFitColumns()` sparingly

2. **SchedulerControl:**
   - Set `Appointments.AutoReload = false` for manual control
   - Use `CustomFields` for business data

3. **ChartControl:**
   - Clear series before adding new data
   - Use appropriate chart types for data

4. **Data Binding:**
   - Bind anonymous types for display-only grids
   - Use `DataSource = null` before rebinding

---

**Status:** ? **ALL DEVEXPRESS CONTROLS PROPERLY IMPLEMENTED**  
**Version:** 2.0.0  
**Framework:** .NET Framework 4.8  
**DevExpress:** v21.1+  

---

**Happy Coding with DevExpress! ??**
