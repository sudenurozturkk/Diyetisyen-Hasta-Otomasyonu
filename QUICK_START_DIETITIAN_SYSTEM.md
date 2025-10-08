# ?? DIETITIAN-PATIENT SYSTEM - QUICK START GUIDE

## ? WHAT'S NEW

Your system has been transformed into a **Dietitian-Patient Automation Platform**!

---

## ?? LOGIN CREDENTIALS

### ?? Dietitians
```
Username: diyetisyen1
Password: diyet123
Name: Dyt. Ayþe Demir
Specialty: Kilo Yönetimi ve Obezite
```

```
Username: diyetisyen2
Password: diyet123
Name: Dyt. Mehmet Yýlmaz
Specialty: Spor Beslenmesi
```

### ????? Patients
```
Username: hasta1
Password: hasta123
Name: Zeynep Kaya
Age: 28, Female
Goal: Weight Loss (75kg ? 60kg)
```

```
Username: hasta2
Password: hasta123
Name: Ali Öztürk
Age: 35, Male  
Condition: Type 2 Diabetes
Goal: Weight Loss (95kg ? 80kg)
```

### ????? Admin
```
Username: admin
Password: admin123
```

---

## ??? DATABASE CHANGES

### New Tables Added (10)
1. **DietitianProfiles** - Dietitian information
2. **Appointments** - Appointment bookings
3. **AvailableSlots** - Dietitian time slots
4. **DietPlans** - Weekly diet plans
5. **DietPlanMeals** - Individual meals in plans
6. **DailyLogs** - Patient daily food tracking
7. **Measurements** - Body measurements
8. **Notifications** - System notifications
9. **PlanModificationRequests** - Plan change requests

**Total**: 18 tables (8 original + 10 new)

---

## ?? KEY FEATURES

### For Patients
- ? Book appointments with dietitians
- ? View & follow diet plans
- ? Log daily meals and water intake
- ? Mark forbidden foods
- ? Request diet plan modifications
- ? Track measurements and progress
- ? Receive notifications

### For Dietitians
- ? Manage available time slots
- ? Approve/reject appointment requests
- ? Create personalized diet plans
- ? Review patient logs
- ? Approve/reject modification requests
- ? Monitor patient progress
- ? Receive notifications

---

## ?? NEW SERVICES

### 1. AppointmentService
Handles appointment booking, approval, and scheduling

### 2. DietPlanService
Manages diet plan creation, meals, and modifications

### 3. NotificationService
Manages system notifications and alerts

---

## ?? HOW TO RUN

### 1. Build Solution
```
Clean solution
Restore NuGet packages
Build solution
```

### 2. Database Setup
The database will auto-create with sample data:
- 2 dietitians with available slots
- 2 patients with profiles
- 15 foods
- 12 exercises

### 3. Login & Test
1. Run application (F5)
2. Login as **hasta1** / **hasta123** (Patient)
3. Or login as **diyetisyen1** / **diyet123** (Dietitian)

---

## ?? TESTING WORKFLOWS

### Test 1: Patient Experience
1. Login as `hasta1`
2. View dashboard
3. Request appointment
4. View diet plan (if exists)
5. Log daily meals

### Test 2: Dietitian Experience
1. Login as `diyetisyen1`
2. View pending appointments
3. Create diet plan for patient
4. Add meals to plan
5. Review patient logs

---

## ?? FORMS TO CREATE (Next Phase)

Priority forms needed:
1. **AppointmentManagementForm** - SchedulerControl
2. **DietPlanManagementForm** - GridControl
3. **DailyLogForm** - GridControl
4. **NotificationCenterForm** - GridControl + AlertControl
5. **PatientDashboardForm** - Dashboard + Charts
6. **DietitianDashboardForm** - Dashboard + Scheduler

---

## ?? SAMPLE DATA

### Dietitian Available Slots
- **Monday**: 09:00-12:00, 13:00-17:00
- **Wednesday**: 09:00-12:00, 13:00-17:00
- **Friday**: 09:00-12:00

### Foods (15)
Yulaf, Tavuk Göðsü, Somon, Brokoli, Pirinç, Yumurta, Yoðurt, Badem, Elma, Muz, Ispanak, Kinoa, Avokado, Süt, Ekmek

### Exercises (12)
Koþu, Yürüyüþ, Bisiklet, Yüzme, Aðýrlýk, Yoga, Pilates, HIIT, Dans, Futbol, Basketbol, Tenis

---

## ?? CODE EXAMPLES

### Book Appointment (Patient)
```csharp
var service = new AppointmentService();
string error;
bool success = service.RequestAppointment(
    patientId: SessionManager.CurrentUserId,
    dietitianId: selectedDietitianId,
    appointmentDate: selectedDateTime,
    durationMinutes: 60,
    appointmentType: "Initial",
    notes: "Ýlk görüþme",
    out error
);
```

### Create Diet Plan (Dietitian)
```csharp
var service = new DietPlanService();
int planId;
string error;

// Create plan
service.CreateDietPlan(
    dietitianId: SessionManager.CurrentUserId,
    patientId: selectedPatientId,
    planName: "Mart 2025 - Kilo Verme",
    startDate: DateTime.Today,
    endDate: DateTime.Today.AddDays(30),
    targetCalories: 1600,
    description: "Saðlýklý kilo verme",
    goals: "Ayda 2-3 kg",
    restrictions: "Þeker ve beyaz un yok",
    out planId,
    out error
);

// Add meals to plan
service.AddMealToPlan(
    planId: planId,
    dayOfWeek: 1, // Monday
    mealType: "Breakfast",
    mealTime: new TimeSpan(8, 0, 0),
    foodId: 1,
    quantity: 50,
    notes: "1 porsiyon",
    displayOrder: 1,
    out error
);
```

### Get Notifications
```csharp
var service = new NotificationService();
var unread = service.GetUnreadNotifications(SessionManager.CurrentUserId);
int count = service.GetUnreadCount(SessionManager.CurrentUserId);
```

---

## ?? NOTIFICATION SYSTEM

Automatic notifications are sent for:
- ? New appointment request
- ? Appointment confirmed
- ? Appointment rejected
- ? New diet plan created
- ? Plan modification requested
- ? Modification approved/rejected

---

## ??? TROUBLESHOOTING

### Database Errors
- Delete old database file and restart
- Database will recreate with new schema

### Login Issues
- Use exact credentials (case-sensitive)
- Check role: Patient or Dietitian

### Missing Data
- Database seeder runs on first startup
- Check console for any seed errors

---

## ?? DOCUMENTATION

- **Full System Docs**: `DIETITIAN_PATIENT_SYSTEM.md`
- **Original Docs**: `README.md`
- **Installation**: `INSTALLATION.md`
- **Quick Reference**: `QUICK_REFERENCE.md`

---

## ?? NEXT STEPS

1. **Test Database Creation**
   - Run app, verify all tables created
   - Check sample data exists

2. **Test Login**
   - Try all demo accounts
   - Verify roles work correctly

3. **Create UI Forms**
   - Start with AppointmentManagementForm
   - Then DietPlanManagementForm
   - Add notification support

4. **Test Workflows**
   - Patient booking appointment
   - Dietitian creating diet plan
   - Notification flow

---

## ? CHECKLIST

Before starting UI development:
- [ ] Build succeeds (0 errors)
- [ ] Database creates successfully
- [ ] Can login as patient (hasta1)
- [ ] Can login as dietitian (diyetisyen1)
- [ ] Sample data exists (check database)
- [ ] All new services compile
- [ ] All new entities in database

---

## ?? YOU NOW HAVE:

? Complete Dietitian-Patient architecture  
? 18 database tables with relationships  
? Role-based authentication (Patient/Dietitian/Admin)  
? 3 major service layers (Appointment, DietPlan, Notification)  
? Sample data with 2 dietitians, 2 patients  
? Notification system foundation  
? Ready for DevExpress UI implementation  

**Next**: Build the forms using DevExpress SchedulerControl, GridControl, ChartControl, and Dashboard!

---

**Status**: ?? **READY TO BUILD UI**

Happy Coding! ??
