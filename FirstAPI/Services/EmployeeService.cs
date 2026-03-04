using AutoMapper;
using FirstAPI.Contexts;
using FirstAPI.Exceptions;
using FirstAPI.Interfaces;
using FirstAPI.Models;
using FirstAPI.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IRepository<int, Employee> _employeeRepository;
        private readonly TimeSheetContext _context;
        private readonly IMapper _mapper;

        public EmployeeService(
            IRepository<int, Employee> employeeRepository,
            TimeSheetContext context,
            IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _context = context;
            _mapper = mapper;
        }

        public async Task<EmployeeProfileDto> GetEmployeeProfile(int employeeId)
        {
            var employee = await _employeeRepository.Get(employeeId);
            return _mapper.Map<EmployeeProfileDto>(employee);
        }

        public async Task<EmployeeProfileDto> GetEmployeeByUsername(string username)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Username == username);

            if (employee == null)
                throw new EntityNotFoundException($"Employee with username '{username}' not found");

            return _mapper.Map<EmployeeProfileDto>(employee);
        }

        public async Task<IEnumerable<EmployeeProfileDto>> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAll();
            return _mapper.Map<IEnumerable<EmployeeProfileDto>>(employees);
        }

        public async Task<PagedResponseDto<EmployeeProfileDto>> GetEmployeesPaginated(EmployeeQueryDto query)
        {
            var queryable = _employeeRepository.GetQueryable();

            // Apply filters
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
                    e.Email.ToLower().Contains(searchLower) ||
                    e.Username.ToLower().Contains(searchLower));
            }

            // Apply sorting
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
                    "department" => query.SortDescending
                        ? queryable.OrderByDescending(e => e.Department)
                        : queryable.OrderBy(e => e.Department),
                    "dateofjoining" => query.SortDescending
                        ? queryable.OrderByDescending(e => e.DateOfJoining)
                        : queryable.OrderBy(e => e.DateOfJoining),
                    _ => queryable.OrderBy(e => e.EmployeeId)
                };
            }
            else
            {
                queryable = queryable.OrderBy(e => e.EmployeeId);
            }

            // Get total count before pagination
            var totalRecords = await queryable.CountAsync();

            // Apply pagination
            var employees = await queryable
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var employeeDtos = _mapper.Map<List<EmployeeProfileDto>>(employees);

            return new PagedResponseDto<EmployeeProfileDto>(
                employeeDtos,
                query.PageNumber,
                query.PageSize,
                totalRecords);
        }

        public async Task<EmployeeProfileDto> UpdateEmployee(int employeeId, EmployeeUpdateDto dto)
        {
            var employee = await _employeeRepository.Get(employeeId);

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;
            employee.Department = dto.Department;
            employee.JobTitle = dto.JobTitle;

            await _employeeRepository.Update(employee);
            return _mapper.Map<EmployeeProfileDto>(employee);
        }

        public async Task<EmployeeProfileDto> DeleteEmployee(int employeeId)
        {
            var employee = await _employeeRepository.Delete(employeeId);
            return _mapper.Map<EmployeeProfileDto>(employee);
        }
    }
}
