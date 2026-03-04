# Postman Collection Usage Guide

## Overview

This guide explains how to import and use the TimeSheet API Postman collection to test all API endpoints including the new pagination features.

## File Information

**File Name:** `TimeSheet_API_Postman_Collection.json`  
**Format:** Postman Collection v2.1.0  
**Compatible With:** Postman v7.0+ and newer versions

## Import Instructions

### Method 1: Import via Postman UI

1. Open Postman application
2. Click on **"Import"** button (top left corner)
3. Select **"File"** tab
4. Click **"Choose Files"** and select `TimeSheet_API_Postman_Collection.json`
5. Click **"Import"**

### Method 2: Drag and Drop

1. Open Postman application
2. Drag the `TimeSheet_API_Postman_Collection.json` file into the Postman window
3. Collection will be imported automatically

## Configuration

### Collection Variables

After importing, configure these variables:

1. Click on the collection name **"TimeSheet API - Complete Collection"**
2. Go to **"Variables"** tab
3. Update the following variables:

| Variable | Default Value | Description |
|----------|---------------|-------------|
| `baseUrl` | `https://localhost:5001/api` | Your API base URL |
| `token` | (empty) | JWT token (auto-populated after login) |

**Example configurations:**
- Local development: `https://localhost:5001/api`
- Production: `https://api.yourdomain.com/api`
- Docker: `http://localhost:8080/api`

## Getting Started

### Step 1: Register a User

1. Navigate to **Authentication → Register**
2. Modify the request body with your details:
```json
{
  "username": "your.username",
  "password": "YourPassword123!",
  "firstName": "Your",
  "lastName": "Name",
  "email": "your.email@example.com",
  "phone": "1234567890",
  "department": "IT",
  "jobTitle": "Developer",
  "role": "Employee"
}
```
3. Click **"Send"**
4. The token will be automatically saved to collection variables

**Available Roles:**
- `Employee` - Basic employee access
- `HR` - HR manager access
- `Admin` - Full administrative access

### Step 2: Login

1. Navigate to **Authentication → Login**
2. Use your credentials:
```json
{
  "username": "your.username",
  "password": "YourPassword123!"
}
```
3. Click **"Send"**
4. Token is automatically saved and will be used for all subsequent requests

### Step 3: Test Endpoints

All endpoints now have the token automatically included in the Authorization header.

## API Endpoints Overview

### 1. Authentication (3 endpoints)
- **POST** `/auth/register` - Register new user
- **POST** `/auth/login` - Login and get JWT token
- **PUT** `/auth/forgot-password` - Reset password

### 2. Employee (7 endpoints)
- **GET** `/employee/profile` - Get current user's profile
- **GET** `/employee/{id}` - Get employee by ID
- **GET** `/employee` - Get all employees
- **GET** `/employee/paginated` - Get employees with pagination ⭐ NEW
- **PUT** `/employee/profile` - Update current user's profile
- **PUT** `/employee/{id}` - Update employee by ID
- **DELETE** `/employee/{id}` - Delete employee

### 3. Timesheet (9 endpoints)
- **POST** `/timesheet` - Create timesheet entry
- **PUT** `/timesheet/{id}` - Update timesheet
- **DELETE** `/timesheet/{id}` - Delete timesheet
- **GET** `/timesheet/{id}` - Get timesheet by ID
- **GET** `/timesheet/my` - Get current user's timesheets
- **GET** `/timesheet` - Get all timesheets
- **GET** `/timesheet/paginated` - Get timesheets with pagination ⭐ NEW
- **PUT** `/timesheet/{id}/approve` - Approve timesheet
- **PUT** `/timesheet/{id}/reject` - Reject timesheet

### 4. Attendance (6 endpoints)
- **POST** `/attendance/check-in` - Check in
- **PUT** `/attendance/check-out` - Check out
- **GET** `/attendance/{id}` - Get attendance by ID
- **GET** `/attendance/my` - Get current user's attendance
- **GET** `/attendance` - Get all attendance records
- **GET** `/attendance/report/{employeeId}` - Get attendance report

### 5. Leave Request (7 endpoints)
- **POST** `/leaverequest` - Create leave request
- **GET** `/leaverequest/{id}` - Get leave request by ID
- **GET** `/leaverequest/my` - Get current user's leave requests
- **GET** `/leaverequest` - Get all leave requests
- **PUT** `/leaverequest/{id}/approve` - Approve leave request
- **PUT** `/leaverequest/{id}/reject` - Reject leave request
- **PUT** `/leaverequest/{id}/cancel` - Cancel leave request

### 6. Project (6 endpoints)
- **POST** `/project` - Create project
- **PUT** `/project/{id}` - Update project
- **DELETE** `/project/{id}` - Delete project
- **GET** `/project/{id}` - Get project by ID
- **GET** `/project` - Get all projects
- **GET** `/project/active` - Get active projects

### 7. Overtime Rule (6 endpoints)
- **POST** `/overtimerule` - Create overtime rule
- **PUT** `/overtimerule/{id}` - Update overtime rule
- **DELETE** `/overtimerule/{id}` - Delete overtime rule
- **GET** `/overtimerule/{id}` - Get overtime rule by ID
- **GET** `/overtimerule` - Get all overtime rules
- **GET** `/overtimerule/active` - Get active overtime rule

## Pagination Endpoints Usage

### Employee Pagination

**Endpoint:** `GET /employee/paginated`

**Query Parameters:**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| `pageNumber` | int | No | 1 | Page number to retrieve |
| `pageSize` | int | No | 10 | Number of items per page (max 100) |
| `sortBy` | string | No | - | Field to sort by: firstName, lastName, email, department, dateOfJoining |
| `sortDescending` | bool | No | false | Sort direction |
| `department` | string | No | - | Filter by department |
| `jobTitle` | string | No | - | Filter by job title |
| `searchTerm` | string | No | - | Search in name, email, username |

**Example Requests:**

1. **Basic pagination:**
```
GET /employee/paginated?pageNumber=1&pageSize=10
```

2. **With sorting:**
```
GET /employee/paginated?pageNumber=1&pageSize=20&sortBy=lastName&sortDescending=false
```

3. **With filters:**
```
GET /employee/paginated?pageNumber=1&pageSize=10&department=IT&searchTerm=john
```

4. **Complete example:**
```
GET /employee/paginated?pageNumber=2&pageSize=25&department=Engineering&sortBy=dateOfJoining&sortDescending=true
```

**Response Format:**
```json
{
  "data": [
    {
      "employeeId": 1,
      "username": "john.doe",
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com",
      "phone": "1234567890",
      "department": "IT",
      "jobTitle": "Developer",
      "dateOfJoining": "2023-01-15T00:00:00"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 150,
  "totalPages": 15,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

### Timesheet Pagination

**Endpoint:** `GET /timesheet/paginated`

**Query Parameters:**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| `pageNumber` | int | No | 1 | Page number to retrieve |
| `pageSize` | int | No | 10 | Number of items per page (max 100) |
| `sortBy` | string | No | - | Field to sort by: date, hoursWorked, status, submittedAt |
| `sortDescending` | bool | No | false | Sort direction |
| `employeeId` | int | No | - | Filter by employee ID |
| `projectId` | int | No | - | Filter by project ID |
| `startDate` | DateTime | No | - | Filter from date (format: YYYY-MM-DD) |
| `endDate` | DateTime | No | - | Filter to date (format: YYYY-MM-DD) |
| `status` | string | No | - | Filter by status: Pending, Approved, Rejected |

**Example Requests:**

1. **Basic pagination:**
```
GET /timesheet/paginated?pageNumber=1&pageSize=20
```

2. **With date range:**
```
GET /timesheet/paginated?pageNumber=1&pageSize=20&startDate=2024-01-01&endDate=2024-12-31
```

3. **With status filter:**
```
GET /timesheet/paginated?pageNumber=1&pageSize=20&status=Approved&sortBy=date&sortDescending=true
```

4. **Complete example:**
```
GET /timesheet/paginated?pageNumber=1&pageSize=25&employeeId=5&projectId=2&startDate=2024-01-01&endDate=2024-03-31&status=Approved&sortBy=date&sortDescending=true
```

## Testing Workflow

### Scenario 1: Employee Self-Service

1. **Register** as Employee
2. **Login** to get token
3. **Get My Profile** - View your profile
4. **Update My Profile** - Update your information
5. **Create Timesheet** - Submit work hours
6. **Get My Timesheets** - View your submissions
7. **Check In** - Mark attendance
8. **Check Out** - Complete attendance
9. **Create Leave Request** - Request time off

### Scenario 2: HR/Admin Management

1. **Login** as HR/Admin
2. **Get Employees Paginated** - View all employees with pagination
3. **Get Timesheets Paginated** - Review all timesheets with filters
4. **Approve/Reject Timesheets** - Process timesheet approvals
5. **Get Attendance Report** - Generate attendance reports
6. **Approve/Reject Leave Requests** - Process leave requests
7. **Create/Manage Projects** - Manage project assignments
8. **Manage Overtime Rules** - Configure overtime policies

### Scenario 3: Testing Pagination

1. **Create multiple employees** (use Register endpoint multiple times)
2. **Get Employees Paginated** with different parameters:
   - Test page navigation: `pageNumber=1`, `pageNumber=2`, etc.
   - Test page sizes: `pageSize=5`, `pageSize=10`, `pageSize=25`
   - Test sorting: `sortBy=firstName`, `sortDescending=true`
   - Test filters: `department=IT`, `searchTerm=john`
3. **Verify response metadata**:
   - Check `totalRecords` matches expected count
   - Verify `totalPages` calculation
   - Confirm `hasPreviousPage` and `hasNextPage` flags

## Tips and Best Practices

### 1. Environment Variables
Create different environments for different stages:
- **Local** - `https://localhost:5001/api`
- **Development** - `https://dev-api.yourdomain.com/api`
- **Production** - `https://api.yourdomain.com/api`

### 2. Token Management
- Token is automatically saved after login/register
- Token expires after a certain period (check your API configuration)
- Re-login if you get 401 Unauthorized errors

### 3. Testing Pagination
- Start with small page sizes (5-10) for testing
- Test edge cases: first page, last page, invalid page numbers
- Verify sorting works correctly in both directions
- Test filter combinations

### 4. Query Parameter Tips
- Disabled parameters in Postman (unchecked) won't be sent
- Enable/disable filters to test different scenarios
- Use Postman's query parameter editor for easy management

### 5. Response Validation
- Check HTTP status codes (200, 400, 401, 404, etc.)
- Verify response structure matches expected format
- Validate pagination metadata (totalPages, hasNextPage, etc.)

## Common Issues and Solutions

### Issue 1: 401 Unauthorized
**Solution:** Login again to refresh your token

### Issue 2: 403 Forbidden
**Solution:** Your user role doesn't have permission. Use an account with appropriate role (HR/Admin)

### Issue 3: SSL Certificate Error
**Solution:** In Postman, go to Settings → General → SSL certificate verification → Turn OFF

### Issue 4: Connection Refused
**Solution:** Ensure your API is running and the baseUrl is correct

### Issue 5: Invalid Date Format
**Solution:** Use ISO 8601 format: `YYYY-MM-DDTHH:mm:ss` or `YYYY-MM-DD`

## Advanced Features

### Pre-request Scripts
The collection includes scripts that automatically:
- Save JWT token after login/register
- Include token in all authenticated requests

### Test Scripts
Login and Register endpoints include test scripts that:
- Automatically extract token from response
- Save token to collection variables
- Enable seamless testing workflow

### Bulk Operations
To test with multiple records:
1. Use Postman Runner
2. Create a CSV/JSON data file
3. Run collection with data file for bulk testing

## Support and Documentation

For more information:
- **API Documentation:** See `PAGINATION_GUIDE.md`
- **Quick Reference:** See `PAGINATION_QUICK_REFERENCE.md`
- **Implementation Details:** See `IMPLEMENTATION_SUMMARY.md`

## Collection Statistics

- **Total Endpoints:** 44
- **Authentication Endpoints:** 3
- **Employee Endpoints:** 7 (including 1 pagination)
- **Timesheet Endpoints:** 9 (including 1 pagination)
- **Attendance Endpoints:** 6
- **Leave Request Endpoints:** 7
- **Project Endpoints:** 6
- **Overtime Rule Endpoints:** 6

## Version History

- **v1.0** - Initial collection with all CRUD operations
- **v1.1** - Added pagination endpoints for Employee and Timesheet
- **v1.2** - Added automatic token management

---

**Happy Testing! 🚀**
