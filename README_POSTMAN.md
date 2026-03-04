# TimeSheet API - Postman Collections

## 🎯 Quick Start - Import ONE File

**Recommended:** Use the single combined file for easiest setup.

### File: `TimeSheet_API_All_Roles.json`

✅ **ONE file** with everything  
✅ **102 endpoints** organized by role  
✅ **274 KB** - Easy to import  
✅ **Ready to use** - Just import and go!

**Import Steps:**
1. Open Postman
2. Click "Import"
3. Select `TimeSheet_API_All_Roles.json`
4. Done!

📖 **See:** `IMPORT_GUIDE.md` for detailed instructions

---

## 📦 Available Files

### Option 1: Single Combined File (Recommended)
| File | Description | Endpoints |
|------|-------------|-----------|
| `TimeSheet_API_All_Roles.json` | All roles in one file | 102 |

### Option 2: Individual Role Files
| File | Role | Endpoints |
|------|------|-----------|
| `TimeSheet_API_Employee_Collection.json` | Employee | 20 |
| `TimeSheet_API_HR_Collection.json` | HR | 38 |
| `TimeSheet_API_Admin_Collection.json` | Admin | 41 |

### Option 3: Complete Reference
| File | Description | Endpoints |
|------|-------------|-----------|
| `TimeSheet_API_Postman_Collection.json` | All endpoints (flat structure) | 44 |

---

## 📚 Documentation Files

| File | Purpose |
|------|---------|
| `IMPORT_GUIDE.md` | Quick start guide for single file |
| `POSTMAN_USAGE_GUIDE.md` | Detailed API documentation |
| `POSTMAN_ROLE_BASED_GUIDE.md` | Role-based collections guide |
| `PAGINATION_GUIDE.md` | Pagination implementation details |
| `PAGINATION_QUICK_REFERENCE.md` | Pagination quick reference |

---

## 🎭 Roles & Permissions

### 👤 Employee (20 endpoints)
- ✅ Manage own profile
- ✅ Submit timesheets
- ✅ Track attendance
- ✅ Request leave
- ✅ View projects (read-only)

### 👔 HR (38 endpoints)
Everything Employee has, PLUS:
- ✅ View all employees (with pagination)
- ✅ Approve/reject timesheets
- ✅ Manage attendance reports
- ✅ Approve/reject leave requests
- ✅ Full project management
- ✅ Overtime rule management

### 👑 Admin (41 endpoints)
Everything HR has, PLUS:
- ✅ Update any employee
- ✅ Delete employees
- ✅ Full system administration

---

## 🚀 Quick Start Guide

### 1. Import Collection
```
Postman → Import → Select TimeSheet_API_All_Roles.json
```

### 2. Configure Base URL
```
Collection → Variables → baseUrl = https://localhost:5001/api
```

### 3. Register User
```
POST /auth/register
Body: { "role": "Employee" }  // or "HR" or "Admin"
```

### 4. Start Testing
```
Use endpoints from your role's folder:
- Employee → 👤 EMPLOYEE ROLE
- HR → 👔 HR ROLE  
- Admin → 👑 ADMIN ROLE
```

---

## 📊 Collection Structure

```
TimeSheet API - All Roles
│
├── 🔐 Authentication (3)
│   ├── Register
│   ├── Login
│   └── Forgot Password
│
├── 👤 EMPLOYEE ROLE (20)
│   ├── My Profile
│   ├── My Timesheets
│   ├── My Attendance
│   ├── My Leave Requests
│   ├── Projects (View)
│   └── Overtime Rules (View)
│
├── 👔 HR ROLE (38)
│   ├── My Profile
│   ├── Employee Management
│   ├── Timesheet Management ⭐ Pagination
│   ├── Attendance Management
│   ├── Leave Request Management
│   ├── Project Management
│   └── Overtime Rule Management
│
└── 👑 ADMIN ROLE (41)
    ├── My Profile
    ├── Employee Management (Full CRUD)
    ├── Timesheet Management ⭐ Pagination
    ├── Attendance Management
    ├── Leave Request Management
    ├── Project Management
    └── Overtime Rule Management
```

---

## ⭐ Key Features

### Automatic Token Management
- Login once, token saved automatically
- Used in all subsequent requests
- No manual header configuration needed

### Pagination Support
Available for HR and Admin:
```
GET /employee/paginated?pageNumber=1&pageSize=10
GET /timesheet/paginated?pageNumber=1&pageSize=20
```

### Pre-configured Examples
- All requests have sample data
- Query parameters included
- Easy to modify and test

### Role-Based Organization
- Clear separation by role
- Easy to find relevant endpoints
- Prevents confusion about permissions

---

## 🔍 Finding What You Need

### By Role:
- **Employee?** → Use 👤 EMPLOYEE ROLE folder
- **HR Manager?** → Use 👔 HR ROLE folder
- **Administrator?** → Use 👑 ADMIN ROLE folder

### By Function:
- **Authentication** → 🔐 Authentication folder
- **Profile Management** → My Profile (in each role)
- **Timesheets** → Timesheet Management
- **Attendance** → Attendance Management
- **Leave Requests** → Leave Request Management
- **Projects** → Project Management
- **Overtime Rules** → Overtime Rule Management

### By Feature:
- **Pagination** → Look for "paginated" endpoints (HR & Admin only)
- **Approvals** → Look for "approve/reject" endpoints (HR & Admin only)
- **Reports** → Attendance Report endpoint (HR & Admin only)

---

## 📖 Documentation

### Quick References
- **Import Guide:** `IMPORT_GUIDE.md` - Start here!
- **API Usage:** `POSTMAN_USAGE_GUIDE.md` - Detailed endpoint docs
- **Pagination:** `PAGINATION_QUICK_REFERENCE.md` - Pagination examples

### Detailed Guides
- **Role-Based Guide:** `POSTMAN_ROLE_BASED_GUIDE.md`
- **Pagination Guide:** `PAGINATION_GUIDE.md`
- **Implementation:** `IMPLEMENTATION_SUMMARY.md`

---

## 🎯 Common Workflows

### Employee Daily Routine
```
1. Login
2. Check In (POST /attendance/check-in)
3. Create Timesheet (POST /timesheet)
4. Check Out (PUT /attendance/check-out)
```

### HR Weekly Review
```
1. Login
2. Get Pending Timesheets (GET /timesheet/paginated?status=Pending)
3. Approve/Reject Timesheets
4. Review Leave Requests
```

### Admin Monthly Audit
```
1. Login
2. Get All Employees (GET /employee/paginated)
3. Review System Data
4. Generate Reports
```

---

## 🔒 Security

### Role-Based Access Control (RBAC)
- Each endpoint checks JWT token for role
- Unauthorized access returns 403 Forbidden
- Token expires after configured period

### Testing Security
```
1. Login as Employee
2. Try HR endpoint → Should get 403
3. Confirms RBAC is working
```

---

## ❓ FAQ

**Q: Which file should I import?**  
A: Import `TimeSheet_API_All_Roles.json` - it has everything in one file.

**Q: Can I use multiple roles?**  
A: No, each user has one role. Register different users for testing different roles.

**Q: Why do I see all roles?**  
A: For reference. You can only call endpoints for your registered role.

**Q: Where is pagination?**  
A: In HR and Admin folders. Look for "paginated" endpoints.

**Q: How do I test different roles?**  
A: Register multiple users with different roles, then login with each.

---

## 🆘 Troubleshooting

| Problem | Solution |
|---------|----------|
| 403 Forbidden | Using wrong role's endpoint. Check your role folder. |
| 401 Unauthorized | Token expired. Login again. |
| Connection refused | API not running. Start your API server. |
| SSL error | Disable SSL verification in Postman settings. |

---

## 📊 Statistics

- **Total Endpoints:** 102 (organized by role)
- **Authentication:** 3 endpoints
- **Employee Endpoints:** 20
- **HR Endpoints:** 38
- **Admin Endpoints:** 41
- **Pagination Endpoints:** 2 (Employee & Timesheet)

---

## ✨ Summary

**ONE file. THREE roles. 102 endpoints. Ready to test!**

Import `TimeSheet_API_All_Roles.json` and start testing immediately.

---

**Need Help?**
- Quick Start: `IMPORT_GUIDE.md`
- Detailed Docs: `POSTMAN_USAGE_GUIDE.md`
- Pagination: `PAGINATION_QUICK_REFERENCE.md`

**Happy Testing! 🚀**
