# Role-Based Postman Collections Guide

## Overview

The TimeSheet API has been organized into **role-based Postman collections**, where each collection contains only the endpoints accessible by that specific role. This makes testing easier and prevents confusion about which endpoints you can access.

## Available Collections

### 1. Employee Role Collection
**File:** `TimeSheet_API_Employee_Collection.json`  
**Total Endpoints:** 20

#### What Employees Can Do:
- ✅ Manage their own profile
- ✅ Create, update, and delete their own timesheets
- ✅ Check in/out for attendance
- ✅ View their own attendance records
- ✅ Create and cancel leave requests
- ✅ View projects (read-only)
- ✅ View active overtime rules (read-only)

#### Folders Included:
1. Authentication (3 endpoints)
2. My Profile (2 endpoints)
3. My Timesheets (5 endpoints)
4. My Attendance (4 endpoints)
5. My Leave Requests (4 endpoints)
6. Projects - View Only (3 endpoints)
7. Overtime Rules - View Only (1 endpoint)

---

### 2. HR Role Collection
**File:** `TimeSheet_API_HR_Collection.json`  
**Total Endpoints:** 38

#### What HR Can Do:
Everything Employees can do, PLUS:
- ✅ View all employees (with pagination)
- ✅ View employee details by ID
- ✅ View all timesheets (with pagination)
- ✅ Approve/reject timesheets
- ✅ View all attendance records
- ✅ Generate attendance reports
- ✅ View all leave requests
- ✅ Approve/reject leave requests
- ✅ Full project management (create, update, delete)
- ✅ Full overtime rule management

#### Folders Included:
1. Authentication (3 endpoints)
2. My Profile (2 endpoints)
3. Employee Management (2 endpoints) - View only
4. Timesheet Management (9 endpoints) - Full access
5. Attendance Management (6 endpoints) - Full access
6. Leave Request Management (7 endpoints) - Full access
7. Project Management (6 endpoints) - Full CRUD
8. Overtime Rule Management (6 endpoints) - Full CRUD

---

### 3. Admin Role Collection
**File:** `TimeSheet_API_Admin_Collection.json`  
**Total Endpoints:** 41

#### What Admins Can Do:
Everything HR can do, PLUS:
- ✅ View all employees (with pagination)
- ✅ Update any employee's profile
- ✅ Delete employees
- ✅ Full system access

#### Folders Included:
1. Authentication (3 endpoints)
2. My Profile (2 endpoints)
3. Employee Management (5 endpoints) - Full CRUD
4. Timesheet Management (9 endpoints) - Full access
5. Attendance Management (6 endpoints) - Full access
6. Leave Request Management (7 endpoints) - Full access
7. Project Management (6 endpoints) - Full CRUD
8. Overtime Rule Management (6 endpoints) - Full CRUD

---

## Quick Comparison Table

| Feature | Employee | HR | Admin |
|---------|----------|-----|-------|
| Manage own profile | ✅ | ✅ | ✅ |
| View other employees | ❌ | ✅ | ✅ |
| Update other employees | ❌ | ❌ | ✅ |
| Delete employees | ❌ | ❌ | ✅ |
| Manage own timesheets | ✅ | ✅ | ✅ |
| View all timesheets | ❌ | ✅ | ✅ |
| Approve/reject timesheets | ❌ | ✅ | ✅ |
| Manage own attendance | ✅ | ✅ | ✅ |
| View all attendance | ❌ | ✅ | ✅ |
| Generate reports | ❌ | ✅ | ✅ |
| Manage own leave requests | ✅ | ✅ | ✅ |
| Approve/reject leave | ❌ | ✅ | ✅ |
| Manage projects | ❌ | ✅ | ✅ |
| Manage overtime rules | ❌ | ✅ | ✅ |
| **Total Endpoints** | **20** | **38** | **41** |

---

## How to Use

### Step 1: Choose Your Collection

Import the collection that matches your role:
- **Employee?** → Import `TimeSheet_API_Employee_Collection.json`
- **HR Manager?** → Import `TimeSheet_API_HR_Collection.json`
- **System Admin?** → Import `TimeSheet_API_Admin_Collection.json`

### Step 2: Configure Base URL

1. Click on the imported collection
2. Go to **Variables** tab
3. Update `baseUrl` to your API URL:
   - Local: `https://localhost:5001/api`
   - Development: `https://dev-api.yourdomain.com/api`
   - Production: `https://api.yourdomain.com/api`

### Step 3: Register/Login

1. Go to **Authentication → Register**
2. Update the request body with your details
3. **IMPORTANT:** Set the `role` field to match your collection:
   - Employee collection → `"role": "Employee"`
   - HR collection → `"role": "HR"`
   - Admin collection → `"role": "Admin"`
4. Click **Send**
5. Token is automatically saved!

### Step 4: Start Testing

All endpoints in your collection are now accessible with your role's permissions.

---

## Example Workflows by Role

### Employee Workflow

```
1. Register/Login as Employee
2. Get My Profile
3. Create Timesheet for today
4. Check In for attendance
5. Check Out at end of day
6. Create Leave Request
7. View My Timesheets
8. View My Attendance
```

### HR Workflow

```
1. Register/Login as HR
2. Get Employees Paginated (view all employees)
3. Get Timesheets Paginated (review submissions)
4. Approve/Reject Timesheets
5. Get Attendance Report for employee
6. Review Leave Requests
7. Approve/Reject Leave Requests
8. Create/Manage Projects
9. Configure Overtime Rules
```

### Admin Workflow

```
1. Register/Login as Admin
2. Get All Employees (full list)
3. Update Employee profiles
4. Delete inactive employees
5. Review all timesheets with pagination
6. Generate attendance reports
7. Manage all leave requests
8. Full project management
9. Configure system-wide overtime rules
```

---

## Pagination Examples by Role

### Employee (No Pagination Access)
Employees don't have access to paginated endpoints. They only see their own data.

### HR - Employee Pagination
```
GET /employee/paginated?pageNumber=1&pageSize=20&department=IT&sortBy=firstName
```

### HR - Timesheet Pagination
```
GET /timesheet/paginated?pageNumber=1&pageSize=25&status=Pending&sortBy=date&sortDescending=true
```

### Admin - Full Pagination Access
Same as HR, plus ability to filter by any criteria and access all data.

---

## Testing Tips by Role

### For Employees:
1. Focus on "My" endpoints (My Profile, My Timesheets, My Attendance)
2. Test creating and updating your own records
3. Verify you can only see your own data
4. Try to access HR/Admin endpoints - should get 403 Forbidden

### For HR:
1. Test pagination with different filters
2. Verify you can see all employees' data
3. Test approval workflows (timesheets, leave requests)
4. Generate reports for different date ranges
5. Try to delete employees - should get 403 Forbidden (Admin only)

### For Admin:
1. Test all CRUD operations on employees
2. Verify full access to all endpoints
3. Test edge cases (deleting active employees, etc.)
4. Verify pagination works with large datasets

---

## Common Scenarios

### Scenario 1: Employee Daily Routine
**Collection:** Employee  
**Steps:**
1. Login
2. Check In (POST /attendance/check-in)
3. Create Timesheet (POST /timesheet)
4. Check Out (PUT /attendance/check-out)
5. View My Timesheets (GET /timesheet/my)

### Scenario 2: HR Weekly Review
**Collection:** HR  
**Steps:**
1. Login
2. Get Pending Timesheets (GET /timesheet/paginated?status=Pending)
3. Review each timesheet
4. Approve/Reject (PUT /timesheet/{id}/approve or /reject)
5. Generate Attendance Report (GET /attendance/report/{employeeId})

### Scenario 3: Admin Monthly Audit
**Collection:** Admin  
**Steps:**
1. Login
2. Get All Employees Paginated (GET /employee/paginated)
3. Review inactive employees
4. Get All Timesheets for month (GET /timesheet/paginated?startDate=...&endDate=...)
5. Generate reports for all departments
6. Update system configurations

---

## Security Notes

### Role-Based Access Control (RBAC)
- Each endpoint checks your JWT token for role claims
- Attempting to access unauthorized endpoints returns **403 Forbidden**
- Token expires after a certain period (check your API configuration)

### Testing Authorization
To verify RBAC is working:
1. Login as Employee
2. Try to access HR endpoint (e.g., GET /employee/paginated)
3. Should receive 403 Forbidden error
4. This confirms role-based security is working

---

## Troubleshooting by Role

### Employee Issues

**Problem:** Can't see other employees' data  
**Solution:** This is expected. Employees only see their own data.

**Problem:** Can't approve timesheets  
**Solution:** Only HR and Admin can approve. This is by design.

### HR Issues

**Problem:** Can't delete employees  
**Solution:** Only Admin role can delete employees.

**Problem:** Pagination not working  
**Solution:** Verify you're using the correct query parameters and have HR or Admin role.

### Admin Issues

**Problem:** Some endpoints still return 403  
**Solution:** Verify your token has "Admin" role claim. Re-login if needed.

---

## File Summary

| File | Role | Endpoints | Best For |
|------|------|-----------|----------|
| `TimeSheet_API_Employee_Collection.json` | Employee | 20 | Daily operations, self-service |
| `TimeSheet_API_HR_Collection.json` | HR | 38 | Management, approvals, reporting |
| `TimeSheet_API_Admin_Collection.json` | Admin | 41 | Full system administration |
| `TimeSheet_API_Postman_Collection.json` | All | 44 | Complete API reference |

---

## Next Steps

1. **Import your role-specific collection**
2. **Configure the baseUrl variable**
3. **Register with the correct role**
4. **Start testing your accessible endpoints**
5. **Refer to POSTMAN_USAGE_GUIDE.md for detailed endpoint documentation**

---

**Happy Testing! 🚀**

Each collection is tailored to your role's permissions, making it easier to test only what you need without confusion about access rights.
