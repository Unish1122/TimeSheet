# Pagination Quick Reference

## Files Created/Modified

### ✅ New Files
- `FirstAPI/Models/DTOs/PaginationDTOs.cs` - Core pagination classes
- `FirstAPI/Extensions/PaginationExtensions.cs` - Helper extension methods
- `PAGINATION_GUIDE.md` - Complete implementation guide
- `PAGINATION_TEMPLATE.md` - Quick implementation template
- `PAGINATION_QUICK_REFERENCE.md` - This file

### ✅ Modified Files
- `FirstAPI/Interfaces/IRepository.cs` - Added `GetQueryable()` method
- `FirstAPI/Repositories/Repository.cs` - Implemented `GetQueryable()` method
- `FirstAPI/Models/DTOs/EmployeeDTOs.cs` - Added `EmployeeQueryDto`
- `FirstAPI/Models/DTOs/TimesheetDTOs.cs` - Added `TimesheetQueryDto`
- `FirstAPI/Models/DTOs/AttendanceDTOs.cs` - Added `AttendanceQueryDto`
- `FirstAPI/Models/DTOs/LeaveRequestDTOs.cs` - Added `LeaveRequestQueryDto`
- `FirstAPI/Models/DTOs/ProjectDTOs.cs` - Added `ProjectQueryDto`
- `FirstAPI/Interfaces/IEmployeeService.cs` - Added pagination method
- `FirstAPI/Services/EmployeeService.cs` - Implemented pagination
- `FirstAPI/Controllers/EmployeeController.cs` - Added pagination endpoint
- `FirstAPI/Interfaces/ITimesheetService.cs` - Added pagination method
- `FirstAPI/Services/TimesheetService.cs` - Implemented pagination
- `FirstAPI/Controllers/TimesheetController.cs` - Added pagination endpoint

## API Endpoints

### Employee Pagination
```http
GET /api/employee/paginated
```

**Query Parameters:**
- `pageNumber` (int, default: 1) - Page number
- `pageSize` (int, default: 10, max: 100) - Items per page
- `sortBy` (string) - Sort field: firstname, lastname, email, department, dateofjoining
- `sortDescending` (bool, default: false) - Sort direction
- `department` (string) - Filter by department
- `jobTitle` (string) - Filter by job title
- `searchTerm` (string) - Search in name, email, username

**Example:**
```
GET /api/employee/paginated?pageNumber=1&pageSize=20&department=IT&sortBy=lastname
```

### Timesheet Pagination
```http
GET /api/timesheet/paginated
```

**Query Parameters:**
- `pageNumber` (int, default: 1)
- `pageSize` (int, default: 10, max: 100)
- `sortBy` (string) - Sort field: date, hoursworked, status, submittedat
- `sortDescending` (bool, default: false)
- `employeeId` (int) - Filter by employee
- `projectId` (int) - Filter by project
- `startDate` (DateTime) - Filter from date
- `endDate` (DateTime) - Filter to date
- `status` (string) - Filter by status: Pending, Approved, Rejected

**Example:**
```
GET /api/timesheet/paginated?pageNumber=1&pageSize=25&employeeId=5&status=Approved&sortBy=date&sortDescending=true
```

## Response Format

```json
{
  "data": [ /* Array of entity DTOs */ ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 150,
  "totalPages": 15,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

## Code Snippets

### Repository Pattern
```csharp
// Get queryable for building queries
var queryable = _repository.GetQueryable();
```

### Apply Filters
```csharp
if (!string.IsNullOrEmpty(query.FilterValue))
    queryable = queryable.Where(e => e.Property == query.FilterValue);
```

### Apply Sorting
```csharp
queryable = query.SortBy?.ToLower() switch
{
    "field1" => query.SortDescending ? queryable.OrderByDescending(e => e.Field1) : queryable.OrderBy(e => e.Field1),
    _ => queryable.OrderBy(e => e.Id)
};
```

### Apply Pagination
```csharp
var totalRecords = await queryable.CountAsync();
var data = await queryable
    .Skip((query.PageNumber - 1) * query.PageSize)
    .Take(query.PageSize)
    .ToListAsync();
```

### Return Paginated Response
```csharp
return new PagedResponseDto<EntityDto>(data, query.PageNumber, query.PageSize, totalRecords);
```

## Testing with cURL

### Basic Request
```bash
curl -X GET "https://localhost:5001/api/employee/paginated?pageNumber=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### With Filters
```bash
curl -X GET "https://localhost:5001/api/employee/paginated?pageNumber=1&pageSize=10&department=IT&searchTerm=john" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### With Sorting
```bash
curl -X GET "https://localhost:5001/api/timesheet/paginated?pageNumber=1&pageSize=20&sortBy=date&sortDescending=true" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## Common Query Combinations

### Get First Page
```
?pageNumber=1&pageSize=10
```

### Get Specific Page
```
?pageNumber=3&pageSize=25
```

### Search and Filter
```
?pageNumber=1&pageSize=10&searchTerm=john&department=IT
```

### Sort Descending
```
?pageNumber=1&pageSize=10&sortBy=dateofjoining&sortDescending=true
```

### Date Range
```
?pageNumber=1&pageSize=20&startDate=2024-01-01&endDate=2024-12-31
```

### Complex Query
```
?pageNumber=2&pageSize=25&employeeId=5&status=Approved&startDate=2024-01-01&sortBy=date&sortDescending=true
```

## Performance Tips

1. **Always add indexes** on filtered/sorted columns
2. **Use `.Include()`** for related entities to avoid N+1 queries
3. **Project early** - select only needed columns when possible
4. **Monitor SQL** - use logging to verify efficient queries
5. **Cache counts** - consider caching total counts for frequently accessed data
6. **Limit page size** - enforce maximum page size (100 in this implementation)

## SQL Generated

### Count Query
```sql
SELECT COUNT(*) FROM Employees WHERE Department = 'IT'
```

### Data Query
```sql
SELECT * FROM Employees 
WHERE Department = 'IT'
ORDER BY LastName
OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY
```

## Validation Rules

- `PageNumber`: Minimum 1
- `PageSize`: Between 1 and 100
- Invalid values return 400 Bad Request
- Model validation happens automatically via data annotations

## Authorization

Both implemented endpoints require authentication and specific roles:
- Employee pagination: `HR` or `Admin` roles
- Timesheet pagination: `HR` or `Admin` roles

## Next Steps

To add pagination to other entities:
1. Create `[Entity]QueryDto` inheriting from `PaginationRequestDto`
2. Add method to service interface: `Task<PagedResponseDto<T>> Get[Entity]sPaginated([Entity]QueryDto query)`
3. Implement method in service using the pattern shown
4. Add controller endpoint with `[FromQuery]` binding
5. Test with various query parameters

See `PAGINATION_TEMPLATE.md` for detailed step-by-step instructions.
