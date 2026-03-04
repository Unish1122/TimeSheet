# Quick Pagination Implementation Template

Use this template to quickly add pagination to any entity in your API.

## Step 1: Create Query DTO

In `FirstAPI/Models/DTOs/[Entity]DTOs.cs`:

```csharp
public class [Entity]QueryDto : PaginationRequestDto
{
    // Add entity-specific filters
    public string? FilterProperty1 { get; set; }
    public int? FilterProperty2 { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
```

## Step 2: Update Service Interface

In `FirstAPI/Interfaces/I[Entity]Service.cs`:

```csharp
public interface I[Entity]Service
{
    // ... existing methods ...
    Task<PagedResponseDto<[Entity]ResponseDto>> Get[Entity]sPaginated([Entity]QueryDto query);
}
```

## Step 3: Implement Service Method

In `FirstAPI/Services/[Entity]Service.cs`:

```csharp
public async Task<PagedResponseDto<[Entity]ResponseDto>> Get[Entity]sPaginated([Entity]QueryDto query)
{
    // 1. Get queryable from repository
    var queryable = _[entity]Repository.GetQueryable();
    
    // 2. Apply filters
    if (!string.IsNullOrEmpty(query.FilterProperty1))
    {
        queryable = queryable.Where(e => e.Property1 == query.FilterProperty1);
    }
    
    if (query.FilterProperty2.HasValue)
    {
        queryable = queryable.Where(e => e.Property2 == query.FilterProperty2.Value);
    }
    
    if (query.StartDate.HasValue)
    {
        queryable = queryable.Where(e => e.Date >= query.StartDate.Value);
    }
    
    if (query.EndDate.HasValue)
    {
        queryable = queryable.Where(e => e.Date <= query.EndDate.Value);
    }
    
    // 3. Apply sorting
    if (!string.IsNullOrEmpty(query.SortBy))
    {
        queryable = query.SortBy.ToLower() switch
        {
            "property1" => query.SortDescending 
                ? queryable.OrderByDescending(e => e.Property1)
                : queryable.OrderBy(e => e.Property1),
            "property2" => query.SortDescending 
                ? queryable.OrderByDescending(e => e.Property2)
                : queryable.OrderBy(e => e.Property2),
            _ => queryable.OrderBy(e => e.Id)
        };
    }
    else
    {
        queryable = queryable.OrderBy(e => e.Id);
    }
    
    // 4. Get total count
    var totalRecords = await queryable.CountAsync();
    
    // 5. Apply pagination
    var entities = await queryable
        .Skip((query.PageNumber - 1) * query.PageSize)
        .Take(query.PageSize)
        .ToListAsync();
    
    // 6. Map to DTOs
    var dtos = _mapper.Map<List<[Entity]ResponseDto>>(entities);
    
    // 7. Return paginated response
    return new PagedResponseDto<[Entity]ResponseDto>(
        dtos,
        query.PageNumber,
        query.PageSize,
        totalRecords);
}
```

## Step 4: Add Controller Endpoint

In `FirstAPI/Controllers/[Entity]Controller.cs`:

```csharp
[HttpGet("paginated")]
[Authorize(Roles = "HR,Admin")]
public async Task<ActionResult<PagedResponseDto<[Entity]ResponseDto>>> GetPaginated(
    [FromQuery] [Entity]QueryDto query)
{
    var result = await _[entity]Service.Get[Entity]sPaginated(query);
    return Ok(result);
}
```

## Example: Implementing for LeaveRequest

### 1. Query DTO (already created)
```csharp
public class LeaveRequestQueryDto : PaginationRequestDto
{
    public int? EmployeeId { get; set; }
    public string? LeaveType { get; set; }
    public string? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
```

### 2. Service Interface
```csharp
public interface ILeaveRequestService
{
    // ... existing methods ...
    Task<PagedResponseDto<LeaveRequestResponseDto>> GetLeaveRequestsPaginated(LeaveRequestQueryDto query);
}
```

### 3. Service Implementation
```csharp
public async Task<PagedResponseDto<LeaveRequestResponseDto>> GetLeaveRequestsPaginated(LeaveRequestQueryDto query)
{
    var queryable = _leaveRequestRepository.GetQueryable()
        .Include(lr => lr.Employee);
    
    // Filters
    if (query.EmployeeId.HasValue)
        queryable = queryable.Where(lr => lr.EmployeeId == query.EmployeeId.Value);
    
    if (!string.IsNullOrEmpty(query.LeaveType))
        queryable = queryable.Where(lr => lr.LeaveType == query.LeaveType);
    
    if (!string.IsNullOrEmpty(query.Status))
        queryable = queryable.Where(lr => lr.Status == query.Status);
    
    if (query.StartDate.HasValue)
        queryable = queryable.Where(lr => lr.StartDate >= query.StartDate.Value);
    
    if (query.EndDate.HasValue)
        queryable = queryable.Where(lr => lr.EndDate <= query.EndDate.Value);
    
    // Sorting
    queryable = !string.IsNullOrEmpty(query.SortBy) ? query.SortBy.ToLower() switch
    {
        "startdate" => query.SortDescending ? queryable.OrderByDescending(lr => lr.StartDate) : queryable.OrderBy(lr => lr.StartDate),
        "leavetype" => query.SortDescending ? queryable.OrderByDescending(lr => lr.LeaveType) : queryable.OrderBy(lr => lr.LeaveType),
        "status" => query.SortDescending ? queryable.OrderByDescending(lr => lr.Status) : queryable.OrderBy(lr => lr.Status),
        _ => queryable.OrderByDescending(lr => lr.CreatedAt)
    } : queryable.OrderByDescending(lr => lr.CreatedAt);
    
    // Pagination
    var totalRecords = await queryable.CountAsync();
    var leaveRequests = await queryable
        .Skip((query.PageNumber - 1) * query.PageSize)
        .Take(query.PageSize)
        .ToListAsync();
    
    var dtos = _mapper.Map<List<LeaveRequestResponseDto>>(leaveRequests);
    
    return new PagedResponseDto<LeaveRequestResponseDto>(dtos, query.PageNumber, query.PageSize, totalRecords);
}
```

### 4. Controller Endpoint
```csharp
[HttpGet("paginated")]
[Authorize(Roles = "HR,Admin")]
public async Task<ActionResult<PagedResponseDto<LeaveRequestResponseDto>>> GetPaginated(
    [FromQuery] LeaveRequestQueryDto query)
{
    var result = await _leaveRequestService.GetLeaveRequestsPaginated(query);
    return Ok(result);
}
```

### 5. Test the API
```http
GET /api/leaverequest/paginated?pageNumber=1&pageSize=10&status=Pending&sortBy=startdate&sortDescending=true
```

## Common Patterns

### Search Across Multiple Fields
```csharp
if (!string.IsNullOrEmpty(query.SearchTerm))
{
    var searchLower = query.SearchTerm.ToLower();
    queryable = queryable.Where(e =>
        e.Field1.ToLower().Contains(searchLower) ||
        e.Field2.ToLower().Contains(searchLower) ||
        e.Field3.ToLower().Contains(searchLower));
}
```

### Date Range Filter
```csharp
if (query.StartDate.HasValue)
    queryable = queryable.Where(e => e.Date >= query.StartDate.Value);

if (query.EndDate.HasValue)
    queryable = queryable.Where(e => e.Date <= query.EndDate.Value);
```

### Enum Filter
```csharp
if (!string.IsNullOrEmpty(query.Status))
{
    if (Enum.TryParse<EntityStatus>(query.Status, true, out var status))
        queryable = queryable.Where(e => e.Status == status);
}
```

### Boolean Filter
```csharp
if (query.IsActive.HasValue)
    queryable = queryable.Where(e => e.IsActive == query.IsActive.Value);
```

### Related Entity Filter
```csharp
if (query.RelatedEntityId.HasValue)
    queryable = queryable.Where(e => e.RelatedEntityId == query.RelatedEntityId.Value);
```

## Checklist

- [ ] Create `[Entity]QueryDto` inheriting from `PaginationRequestDto`
- [ ] Add filter properties to query DTO
- [ ] Update `I[Entity]Service` interface with paginated method
- [ ] Implement paginated method in service
- [ ] Add filters to queryable
- [ ] Add sorting logic
- [ ] Apply Skip/Take for pagination
- [ ] Map to response DTOs
- [ ] Add controller endpoint with `[FromQuery]` binding
- [ ] Test with various query parameters
- [ ] Verify SQL queries are efficient (use logging/profiler)
- [ ] Add appropriate authorization attributes
