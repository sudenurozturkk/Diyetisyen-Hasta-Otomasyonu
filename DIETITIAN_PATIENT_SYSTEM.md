# ?? DIETITIAN-PATIENT AUTOMATION SYSTEM

## ? TRANSFORMATION COMPLETE

The system has been successfully transformed from a general Health & Diet Tracking system to a comprehensive **Dietitian-Patient Automation System** with role-based functionality.

---

## ?? NEW SYSTEM OVERVIEW

### System Roles
1. **Patient (Hasta)** - Can manage their diet plan, log meals, book appointments
2. **Dietitian (Diyetisyen)** - Can manage patients, create diet plans, approve modifications
3. **Admin** - System administration

---

## ?? NEW DATABASE SCHEMA

### Added Tables (10 New Tables)

1. **DietitianProfiles** - Professional information for dietitians
2. **Appointments** - Appointment bookings between patients and dietitians
3. **AvailableSlots** - Dietitian available time slots
4. **DietPlans** - Weekly diet plans created by dietitians
5. **DietPlanMeals** - Individual meals in diet plans
6. **DailyLogs** - Patient daily food tracking
7. **Measurements** - Patient body measurements over time
8. **Notifications** - System notifications
9. **PlanModificationRequests** - Patient requests for diet plan changes

### Total Tables: 18
- 8 Original + 10 New Dietitian-Patient tables

---

## ?? DEMO ACCOUNTS

### Dietitians
| Username | Password | Name | Specialization |
|----------|----------|------|----------------|
| diyetisyen1 | diyet123 | Dyt. Ayþe Demir | Kilo Yönetimi ve Obezite |
| diyetisyen2 | diyet123 | Dyt. Mehmet Yýlmaz | Spor Beslenmesi |

### Patients
| Username | Password | Name | Info |
|----------|----------|------|------|
| hasta1 | hasta123 | Zeynep Kaya | Female, 28 years, Goal: Weight loss |
| hasta2 | hasta123 | Ali Öztürk | Male, 35 years, Type 2 Diabetes |

### Admin
| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Admin |

---

## ?? NEW SERVICES CREATED

### 1. AppointmentService
**Location**: `HealthDietAutomation.BLL/Services/AppointmentService.cs`

**Features**:
- `RequestAppointment()` - Patient requests appointment
- `ApproveAppointment()` - Dietitian approves
- `RejectAppointment()` - Dietitian rejects
- `GetUserAppointments()` - Get appointments for user
- `GetPendingAppointments()` - Pending requests for dietitian
- `AddAvailableSlot()` - Dietitian manages time slots
- `GetDietitianSlots()` - Get available slots
- Automatic conflict detection
- Automatic notification creation

### 2. DietPlanService
**Location**: `HealthDietAutomation.BLL/Services/DietPlanService.cs`

**Features**:
- `CreateDietPlan()` - Dietitian creates plan for patient
- `AddMealToPlan()` - Add meals to diet plan
- `GetActivePlanForPatient()` - Get current active plan
- `GetPlanMeals()` - Get all meals in plan
- `RequestModification()` - Patient requests change
- `ApproveModification()` - Dietitian approves change
- `GetPendingModifications()` - Dietitian's pending requests
- Automatic calorie/macro calculation
- Notification system integration

### 3. NotificationService
**Location**: `HealthDietAutomation.BLL/Services/NotificationService.cs`

**Features**:
- `GetUserNotifications()` - All notifications
- `GetUnreadNotifications()` - Unread only
- `GetUnreadCount()` - Badge count
- `MarkAsRead()` - Mark single notification
- `MarkAllAsRead()` - Clear all
- `CreateNotification()` - Create new
- `DeleteNotification()` - Remove notification

---

## ?? NEW REPOSITORIES

1. **AppointmentRepository** - Appointment CRUD with custom queries
2. **DietPlanRepository** - Diet plan management
3. **NotificationRepository** - Notification management

---

## ?? FORMS TO CREATE (Next Phase)

### 1. AppointmentManagementForm
**For Patients:**
- View available time slots (SchedulerControl)
- Request appointment
- View upcoming appointments
- View appointment history

**For Dietitians:**
- Manage available slots
- View pending requests
- Approve/reject appointments
- View upcoming appointments

### 2. DietPlanManagementForm
**For Patients:**
- View current diet plan (GridControl)
- Request modifications
- View plan history

**For Dietitians:**
- Create new diet plans
- Add/edit meals in plan
- View patient plans
- Approve modification requests

### 3. DailyLogForm
**For Patients:**
- Log daily meals
- Mark forbidden foods
- Add water intake
- Add notes
- View daily summary

### 4. MeasurementTrackingForm
**For Both:**
- Add new measurements
- View progress charts (ChartControl)
- Compare with goals

### 5. NotificationCenterForm
**For Both:**
- View all notifications
- Filter by type
- Mark as read
- Take actions (approve/reject)

### 6. PatientDashboardForm
**For Patients:**
- Today's calories vs goal
- Current weight vs target
- Upcoming appointments
- Pending notifications
- Progress charts

### 7. DietitianDashboardForm
**For Dietitians:**
- Active patients count
- Pending appointments
- Pending modification requests
- Patient progress overview
- Schedule view

---

## ?? NOTIFICATION TYPES

| Type | Trigger | Recipient |
|------|---------|-----------|
| AppointmentRequest | Patient books appointment | Dietitian |
| AppointmentConfirmed | Dietitian approves | Patient |
| AppointmentRejected | Dietitian rejects | Patient |
| DietPlanCreated | Dietitian creates plan | Patient |
| PlanModificationRequest | Patient requests change | Dietitian |
| ModificationApproved | Dietitian approves | Patient |
| ModificationRejected | Dietitian rejects | Patient |
| Reminder | System reminder | Both |

---

## ?? DEVEXPRESS CONTROLS TO USE

### SchedulerControl (Appointments)
```csharp
// Dietitian's schedule with available slots
schedulerControl.Start = DateTime.Today;
schedulerControl.ActiveViewType = SchedulerViewType.Week;
schedulerControl.DataSource = appointments;
```

### GridControl (Diet Plan)
```csharp
// Diet plan with meals
gridControl.DataSource = planMeals;
gridView.GroupBy("DayOfWeek");
gridView.SummaryFooter = "TotalCalories";
```

### ChartControl (Progress)
```csharp
// Weight progress chart
var series = new Series("Weight", ViewType.Line);
foreach(var measurement in measurements)
{
    series.Points.Add(new SeriesPoint(measurement.Date, measurement.Weight));
}
```

### TileControl (Dashboard)
```csharp
// Quick stats tiles
tileControl.Items.Add(new TileItem { 
    Text = "Today's Calories",
    Value = "1450 / 1600"
});
```

### AlertControl (Notifications)
```csharp
// Toast notifications
alertControl.Show(this, "Yeni Bildirim", message);
```

---

## ?? WORKFLOW EXAMPLES

### Patient Booking Appointment
1. Patient logs in
2. Opens AppointmentForm
3. Selects dietitian
4. Views available slots in SchedulerControl
5. Clicks empty slot ? Request appointment dialog
6. Fills notes, confirms
7. **Notification sent to dietitian**
8. Appointment status: "Pending"

### Dietitian Approving Appointment
1. Dietitian logs in
2. Sees notification badge
3. Opens NotificationCenter
4. Clicks "Yeni Randevu Talebi"
5. Views appointment details
6. Clicks "Onayla" or "Reddet"
7. **Notification sent to patient**
8. Appointment status: "Confirmed" or "Rejected"

### Patient Requesting Diet Plan Change
1. Patient views diet plan in DietPlanForm
2. Selects a meal ? Right click ? "Deðiþiklik Talep Et"
3. Dialog: Select reason, suggest alternative
4. Submits request
5. **Notification sent to dietitian**

### Dietitian Creating Diet Plan
1. Dietitian selects patient
2. Opens "Yeni Plan Oluþtur"
3. Sets plan details (name, dates, target calories)
4. Adds meals for each day (GridControl)
5. For each meal:
   - Select food from LookUpEdit
   - Set quantity
   - Set meal time
   - Calories auto-calculated
6. Saves plan
7. **Notification sent to patient**

---

## ??? SAMPLE DATA SEEDED

### Dietitians: 2
- Dyt. Ayþe Demir (Kilo Yönetimi)
- Dyt. Mehmet Yýlmaz (Spor Beslenmesi)

### Patients: 2
- Zeynep Kaya (28F, Weight loss goal)
- Ali Öztürk (35M, Diabetic)

### Available Slots
- Monday: 09:00-12:00, 13:00-17:00
- Wednesday: 09:00-12:00, 13:00-17:00
- Friday: 09:00-12:00

### Foods: 15 items
### Exercises: 12 types

---

## ?? NEXT STEPS TO COMPLETE

### Phase 1: Core Forms (PRIORITY)
- [ ] Update MainForm with role-based ribbon menu
- [ ] Create AppointmentManagementForm
- [ ] Create DietPlanManagementForm
- [ ] Create DailyLogForm
- [ ] Create NotificationCenterForm

### Phase 2: Dashboards
- [ ] Create PatientDashboardForm
- [ ] Create DietitianDashboardForm
- [ ] Add progress charts

### Phase 3: Advanced Features
- [ ] MeasurementTrackingForm
- [ ] XtraReport for weekly summaries
- [ ] Real-time notifications
- [ ] SMS/Email reminders

### Phase 4: Web API (Future)
- [ ] Create HealthDietAutomation.WebAPI project
- [ ] RESTful endpoints
- [ ] JWT authentication
- [ ] Mobile app support

---

## ?? CODE EXAMPLES

### Request Appointment (Service Layer)
```csharp
var service = new AppointmentService();
string error;
bool success = service.RequestAppointment(
    patientId: SessionManager.CurrentUserId,
    dietitianId: selectedDietitianId,
    appointmentDate: selectedDate,
    durationMinutes: 60,
    appointmentType: "Initial",
    notes: "Ýlk görüþme",
    out error
);
```

### Create Diet Plan (Service Layer)
```csharp
var service = new DietPlanService();
int planId;
string error;
bool success = service.CreateDietPlan(
    dietitianId: SessionManager.CurrentUserId,
    patientId: selectedPatientId,
    planName: "Kilo Verme Planý - Mart 2025",
    startDate: DateTime.Today,
    endDate: DateTime.Today.AddDays(30),
    targetCalories: 1600,
    description: "Saðlýklý kilo verme programý",
    goals: "Ayda 2-3 kg kilo kaybý",
    restrictions: "Þeker, beyaz un yok",
    out planId,
    out error
);
```

### Get Notifications
```csharp
var service = new NotificationService();
var unreadNotifications = service.GetUnreadNotifications(SessionManager.CurrentUserId);
int unreadCount = service.GetUnreadCount(SessionManager.CurrentUserId);

// Show in UI
lblNotificationBadge.Text = unreadCount.ToString();
gridNotifications.DataSource = unreadNotifications;
```

---

## ? COMPLETED WORK

### Entity Models (9 New)
- ? DietitianProfile
- ? Appointment
- ? AvailableSlot
- ? DietPlan
- ? DietPlanMeal
- ? DailyLog
- ? Measurement
- ? Notification
- ? PlanModificationRequest

### Services (3 New)
- ? AppointmentService
- ? DietPlanService
- ? NotificationService

### Repositories (3 New)
- ? AppointmentRepository
- ? DietPlanRepository
- ? NotificationRepository

### Database
- ? Updated DbContext with all new entities
- ? Updated DatabaseSeeder with role-based sample data
- ? Configured relationships

### Authentication
- ? Updated User entity for Dietitian/Patient roles
- ? Updated LoginForm with role display
- ? Role-based session management

---

## ?? TESTING SCENARIOS

### Test 1: Patient Workflow
1. Login as `hasta1` / `hasta123`
2. View dashboard (upcoming appointments, current plan)
3. Book appointment with dietitian
4. View diet plan
5. Log daily meals
6. Request diet plan modification

### Test 2: Dietitian Workflow
1. Login as `diyetisyen1` / `diyet123`
2. View pending appointment requests
3. Approve/reject appointments
4. Create diet plan for patient
5. Add meals to plan (breakfast, lunch, dinner, snacks)
6. Review patient modification requests
7. Approve/reject modifications

### Test 3: Notification Flow
1. Patient books appointment ? Dietitian receives notification
2. Dietitian approves ? Patient receives notification
3. Patient requests modification ? Dietitian receives notification
4. Dietitian responds ? Patient receives notification

---

## ?? DOCUMENTATION

All changes are backward compatible with the existing codebase. The original features (meal tracking, exercise logging, etc.) are still available and now enhanced with role-based access.

---

## ?? ACHIEVEMENT

? Complete Dietitian-Patient Automation System architecture ready  
? 18 database tables with relationships  
? 3 major new service layers  
? Role-based authentication and authorization  
? Notification system foundation  
? Sample data with 2 dietitians and 2 patients  
? Ready for UI implementation  

---

**Next**: Implement the core forms (Appointment, DietPlan, DailyLog, Notifications) using DevExpress controls!

---

**Status**: ?? **ARCHITECTURE COMPLETE - READY FOR UI IMPLEMENTATION**
