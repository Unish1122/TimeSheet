# Quick Import Guide - Single File

## 📦 ONE File for Everything

**File Name:** `TimeSheet_API_All_Roles.json`  
**File Size:** ~274 KB  
**Total Endpoints:** 102 (organized by role)

## 🚀 Quick Start (3 Steps)

### Step 1: Import into Postman
1. Open Postman
2. Click **"Import"** button (top left)
3. Select **`TimeSheet_API_All_Roles.json`**
4. Click **"Import"**

### Step 2: Configure Base URL
1. Click on the collection name
2. Go to **"Variables"** tab
3. Update `baseUrl`:
   - Local: `https://localhost:5001/api`
   - Production: `https://your-api-url.com/api`

### Step 3: Register & Login
1. Go to **🔐 Authentication → Register**
2. Change the `role` field to your role:
   - `"role": "Employee"` - For employee access
   - `"role": "HR"` - For HR manager access
   - `"role": "Admin"` - For admin access
3. Click **Send**
4. Token is automatically saved!

## 📁 Collection Structure

```
TimeSheet API - All Roles (Single File)
│
├── 🔐 Authentication (All Roles) - 3 endpoints
│   ├── Register
│   ├── Login
│   └── Forgot Password
│
├── 👤 EMPLOYEE ROLE - 20 endpoints
│   ├── My Profile (2)
│   ├── My Timesheets (5)
│   ├── My Attendance (4)
│   ├── My Leave Requests (4)
│   ├── Projects - View Only (3)
│   └── Overtime Rules - View Only (1)
│
├── 👔 HR ROLE - 38 endpoints
│   ├── My Profile (2)
│   ├── Employee Management (2)
│   ├── Timesheet Management (9) ⭐ Includes Pagination
│   ├── Attendance Management (6)
│   ├── Leave Request Management (7)
│   ├── Project Management (6)
│   └── Overtime Rule Management (6)
│
└── 👑 ADMIN ROLE - 41 endpoints
    ├── My Profile (2)
    ├── Employee Management (5) ⭐ Full CRUD
    ├── Timesheet Management (9) ⭐ Includes Pagination
    ├── Attendance Management (6)
    ├── Leave Request Management (7)
    ├── Project Management (6)
    └── Overtime Rule Management (6)
```

## 🎯 How to Use by Role

### If You're an Employee:
1. Register with `"role": "Employee"`
2. Use endpoints under **👤 EMPLOYEE ROLE** folder
3. You can only manage your own data

### If You're HR:
1. Register with `"role": "HR"`
2. Use endpoints under **👔 HR ROLE** folder
3. You can view/manage all employees' data
4. You can approve/reject timesheets and leave requests

### If You're Admin:
1. Register with `"role": "Admin"`
2. Use endpoints under **👑 ADMIN ROLE** folder
3. You have full access to everything
4. You can delete employees and modify system settings

## ⭐ Key Features

✅ **Single file import** - Everything in one place  
✅ **Organized by role** - Easy to find what you need  
✅ **Automatic token management** - Login once, use everywhere  
✅ **Pagination included** - HR and Admin have pagination endpoints  
✅ **Pre-configured examples** - Ready-to-use request bodies  
✅ **Role-based organization** - Clear separation of permissions  

## 🔍 Finding Endpoints

### Quick Navigation:
- **Employee endpoints?** → Look under 👤 EMPLOYEE ROLE
- **HR management?** → Look under 👔 HR ROLE
- **Admin operations?** → Look under 👑 ADMIN ROLE
- **Login/Register?** → Look under 🔐 Authentication

### Search Feature:
Use Postman's search (Ctrl+K or Cmd+K) to quickly find endpoints:
- Search "pagination" → Find paginated endpoints
- Search "approve" → Find approval endpoints
- Search "my" → Find personal endpoints

## 📊 Pagination Examples

### Employee Pagination (HR & Admin only)
```
GET /employee/paginated?pageNumber=1&pageSize=10&department=IT&sortBy=firstName
```

### Timesheet Pagination (HR & Admin only)
```
GET /timesheet/paginated?pageNumber=1&pageSize=20&status=Pending&sortBy=date&sortDescending=true
```

## 🔒 Security Testing

### Test Role-Based Access:
1. Login as Employee
2. Try to access HR endpoint (e.g., GET /employee/paginated)
3. Should get **403 Forbidden**
4. This confirms RBAC is working correctly

## ❓ Common Questions

**Q: Can I use multiple roles at once?**  
A: No, each user has one role. Register different users for different roles.

**Q: Which folder should I use?**  
A: Use the folder that matches your registered role:
- Registered as Employee? → Use 👤 EMPLOYEE ROLE
- Registered as HR? → Use 👔 HR ROLE
- Registered as Admin? → Use 👑 ADMIN ROLE

**Q: Why do I see all roles if I'm just an employee?**  
A: The collection shows all endpoints for reference. You can only successfully call endpoints for your role. Others will return 403 Forbidden.

**Q: Can I delete the other role folders?**  
A: Yes, but it's better to keep them for reference. They don't affect your API calls.

## 🎨 Visual Guide

```
Import File → Configure URL → Register/Login → Use Your Role's Folder
     ↓              ↓               ↓                    ↓
  [Import]      [Variables]    [Auth/Register]    [👤 or 👔 or 👑]
```

## 📝 Quick Reference

| Role | Folder | Endpoints | Can Do |
|------|--------|-----------|--------|
| Employee | 👤 | 20 | Self-service only |
| HR | 👔 | 38 | View all + Approvals |
| Admin | 👑 | 41 | Full system access |

## 🆘 Troubleshooting

**Problem:** 403 Forbidden error  
**Solution:** You're trying to access an endpoint your role doesn't have permission for. Use endpoints from your role's folder.

**Problem:** 401 Unauthorized  
**Solution:** Token expired or not set. Login again.

**Problem:** Can't see pagination endpoints  
**Solution:** Pagination is only available for HR and Admin roles.

## ✨ That's It!

You now have ONE file with everything organized by role. Just import, configure, and start testing!

---

**File:** `TimeSheet_API_All_Roles.json`  
**Compatible with:** Postman v7.0+  
**Format:** Postman Collection v2.1.0
