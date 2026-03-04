# Pagination Implementation Guide

This guide demonstrates the complete pagination implementation following clean architecture principles in ASP.NET Web API.

## Architecture Overview

```
Controller → Service → Repository → Database
     ↓          ↓          ↓
   DTOs    Business    Data Access
           Logic
```

## 1. Pagination DTOs

### Base Pagination Request DTO
Located in: `FirstAPI/Models/DTOs/PaginationDTOs.cs`

```csharp
public class PaginationRequestDto
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
}
```

### Paginated Response DTO
```csharp
public class PagedResponseDto<T>
{
    public List<T> Data { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }

    public PagedResponseDto(List<T> data, int pageNumber, int pageSize, int totalRecords)
    {
        Data = data;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalRecords = totalRecords;
        TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
        HasPreviousPage = pageNumber > 1;
        HasNextPage = pageNumber < TotalPages;
    }
}
```

### Entity-Specific Query DTOs
Inherit from `PaginationRequestDto` and add filters:

```csharp
public class EmployeeQueryDto : PaginationRequestDto
{
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
    public string? SearchTerm { get; set; }
}

public class TimesheetQueryDto : PaginationRequestDto
{
    public int? EmployeeId { get; set; }
    public int? ProjectId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Status { get; set; }
}
```

## 2. Repository Layer

### Interface
```csharp
public interface IRepository<K, T> where T : class
{
    Task<T> Add(T entity);
    Task<T> Update(T entity);
    Task<T> Delete(K key);
    Task<T> Get(K key);
    Task<IEnumerable<T>> GetAll();
    IQueryable<T> GetQueryable(); // Added for pagination
}
```

### Implementation
```csharp
public class Repository<K, T> : IRepository<K, T> where T : class
{
    private readonly TimeSheetContext _context;

    public Repository(TimeSheetContext context)
    {
        _context = context;
    }

    // ... other methods ...

    public IQueryable<T> GetQueryable()
    {
        return _context.Set<T>().AsQueryable();
    }
}
```

**Key Points:**
- Returns `IQueryable<T>` instead of materialized data
- Allows service layer to build queries before execution
- Enables efficient filtering and pagination at database level

## 3. Service Layer

### Interface
```csharp
public interface IEmployeeService
{
    Task<EmployeeProfileDto> GetEmployeeProfile(int employeeId);
    Task<IEnumerable<EmployeeProfileDto>> GetAllEmployees();
    Task<PagedResponseDto<EmployeeProfileDto>> GetEmployeesPaginated(EmployeeQueryDto query);
    // ... other methods ...
}
```

### Implementation
```csharp
public async Task<PagedResponseDto<EmployeeProfileDto>> GetEmployeesPaginated(EmployeeQueryDto query)
{
    // 1. Get queryable from repository
    var queryable = _employeeRepository.GetQueryable();

    // 2. Apply filters
    if (!string.IsNullOrEmpty(query.Department))
    {
        queryable = queryable.Where(e => e.Department == query.Department);
    }

    if (!string.IsNullOrEmpty(query.JobTitle))
    {
        queryable = queryable.Where(e => e.JobTitle == query.JobTitle);
    }

    if (!string.IsNullOrEmpty(query.SearchTerm))
    {
        var searchLower = query.SearchTerm.ToLower();
        queryable = queryable.Where(e =>
            e.FirstName.ToLower().Contains(searchLower) ||
            e.LastName.ToLower().Contains(searchLower) ||
            e.Email.ToLower().Contains(searchLower));
    }

    // 3. Apply sorting
    if (!string.IsNullOrEmpty(query.SortBy))
    {
        queryable = query.SortBy.ToLower() switch
        {
            "firstname" => query.SortDescending
                ? queryable.OrderByDescending(e => e.FirstName)
                : queryable.OrderBy(e => e.FirstName),
            "lastname" => query.SortDescending
                ? queryable.OrderByDescending(e => e.LastName)
                : queryable.OrderBy(e => e.LastName),
            "email" => query.SortDescending
                ? queryable.OrderByDescending(e => e.Email)
                : queryable.OrderBy(e => e.Email),
            _ => queryable.OrderBy(e => e.EmployeeId)
        };
    }
    else
    {
        queryable = queryable.OrderBy(e => e.EmployeeId);
    }

    // 4. Get total count (executes COUNT query)
    var totalRecords = await queryable.CountAsync();

    // 5. Apply pagination using Skip and Take
    var employees = await queryable
        .Skip((query.PageNumber - 1) * query.PageSize)
        .Take(query.PageSize)
        .ToListAsync();

    // 6. Map to DTOs
    var employeeDtos = _mapper.Map<List<EmployeeProfileDto>>(employees);

    // 7. Return paginated response
    return new PagedResponseDto<EmployeeProfileDto>(
        employeeDtos,
        query.PageNumber,
        query.PageSize,
        totalRecords);
}
```

**Key Points:**
- Build query incrementally before execution
- `CountAsync()` executes first to get total records
- `Skip()` and `Take()` translate to SQL `OFFSET` and `FETCH`
- Only requested page data is retrieved from database
- Mapping happens after data retrieval

## 4. Controller Layer

```csharp
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet("paginated")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<PagedResponseDto<EmployeeProfileDto>>> GetPaginated(
        [FromQuery] EmployeeQueryDto query)
    {
        var result = await _employeeService.GetEmployeesPaginated(query);
        return Ok(result);
    }
}
```

**Key Points:**
- Use `[FromQuery]` to bind query parameters to DTO
- Query parameters are automatically validated using data annotations
- Returns `PagedResponseDto<T>` with metadata

## 5. API Usage Examples

### Basic Pagination
```http
GET /api/employee/paginated?pageNumber=1&pageSize=10
```

### With Filters
```http
GET /api/employee/paginated?pageNumber=2&pageSize=20&department=IT&searchTerm=john
```

### With Sorting
```http
GET /api/employee/paginated?pageNumber=1&pageSize=10&sortBy=firstname&sortDescending=false
```

### Complete Example
```http
GET /api/employee/paginated?pageNumber=1&pageSize=25&department=Engineering&sortBy=lastname&sortDescending=true
```

### Response Example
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
      "department": "Engineering",
      "jobTitle": "Senior Developer",
      "dateOfJoining": "2023-01-15T00:00:00"
    }
  ],
  "pageNumber": 1,
  "pageSize": 25,
  "totalRecords": 150,
  "totalPages": 6,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

## 6. Timesheet Pagination Example

### Controller
```csharp
[HttpGet("paginated")]
[Authorize(Roles = "HR,Admin")]
public async Task<ActionResult<PagedResponseDto<TimesheetResponseDto>>> GetPaginated(
    [FromQuery] TimesheetQueryDto query)
{
    var result = await _timesheetService.GetTimesheetsPaginated(query);
    return Ok(result);
}
```

### Service Implementation
```csharp
public async Task<PagedResponseDto<TimesheetResponseDto>> GetTimesheetsPaginated(TimesheetQueryDto query)
{
    var queryable = _timesheetRepository.GetQueryable()
        .Include(t => t.Employee)
        .Include(t => t.Project);

    // Apply filters
    if (query.EmployeeId.HasValue)
        queryable = queryable.Where(t => t.EmployeeId == query.EmployeeId.Value);

    if (query.ProjectId.HasValue)
        queryable = queryable.Where(t => t.ProjectId == query.ProjectId.Value);

    if (query.StartDate.HasValue)
        queryable = queryable.Where(t => t.Date >= query.StartDate.Value);

    if (query.EndDate.HasValue)
        queryable = queryable.Where(t => t.Date <= query.EndDate.Value);

    if (!string.IsNullOrEmpty(query.Status))
    {
        if (Enum.TryParse<TimesheetStatus>(query.Status, true, out var status))
            queryable = queryable.Where(t => t.Status == status);
    }

    // Apply sorting
    queryable = !string.IsNullOrEmpty(query.SortBy) ? query.SortBy.ToLower() switch
    {
        "date" => query.SortDescending ? queryable.OrderByDescending(t => t.Date) : queryable.OrderBy(t => t.Date),
        "hoursworked" => query.SortDescending ? queryable.OrderByDescending(t => t.HoursWorked) : queryable.OrderBy(t => t.HoursWorked),
        _ => queryable.OrderByDescending(t => t.Date)
    } : queryable.OrderByDescending(t => t.Date);

    // Get total and paginate
    var totalRecords = await queryable.CountAsync();
    var timesheets = await queryable
        .Skip((query.PageNumber - 1) * query.PageSize)
        .Take(query.PageSize)
        .ToListAsync();

    var timesheetDtos = timesheets.Select(MapToDto).ToList();

    return new PagedResponseDto<TimesheetResponseDto>(
        timesheetDtos, query.PageNumber, query.PageSize, totalRecords);
}
```

### API Usage
```http
GET /api/timesheet/paginated?pageNumber=1&pageSize=20&employeeId=5&startDate=2024-01-01&endDate=2024-12-31&status=Approved&sortBy=date&sortDescending=true
```

## 7. Best Practices

1. **Always validate input**: Use data annotations on DTOs
2. **Set reasonable limits**: Max page size of 100 prevents abuse
3. **Default values**: Provide sensible defaults (page 1, size 10)
4. **Count before pagination**: Get total records for UI pagination controls
5. **Use IQueryable**: Build queries before execution for efficiency
6. **Include navigation properties**: Use `.Include()` for related data
7. **Apply filters first**: Filter before sorting and pagination
8. **Consistent ordering**: Always apply ordering for predictable results
9. **Return metadata**: Include pagination info in response
10. **Consider caching**: Cache total counts for frequently accessed data

## 8. Performance Considerations

- **Database indexes**: Ensure filtered and sorted columns are indexed
- **Projection**: Select only needed columns when possible
- **Avoid N+1 queries**: Use `.Include()` for related entities
- **Async operations**: Use async/await throughout the chain
- **Connection pooling**: Leverage EF Core's connection pooling
- **Query optimization**: Monitor generated SQL queries

## 9. Testing the Implementation

### Using cURL
```bash
curl -X GET "https://localhost:5001/api/employee/paginated?pageNumber=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### Using Postman
1. Create GET request to `/api/employee/paginated`
2. Add query parameters in Params tab
3. Add Authorization header with Bearer token
4. Send request and verify response structure

## Summary

This implementation provides:
- ✅ Clean separation of concerns
- ✅ Reusable pagination components
- ✅ Efficient database queries
- ✅ Flexible filtering and sorting
- ✅ Type-safe DTOs with validation
- ✅ Rich response metadata
- ✅ Easy to extend for new entities
