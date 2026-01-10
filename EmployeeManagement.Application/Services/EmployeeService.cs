using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeService(IEmployeeRepository repo) => _repo = repo;

        public async Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Department))
                throw new ArgumentException("Department is required (partition key).");

            var employee = new Employee
            {
                FullName = req.FullName,
                Email = req.Email,
                Role = req.Role,
                Department = req.Department
            };

            var created = await _repo.CreateAsync(employee);

            return new EmployeeResponse
            {
                Id = created.Id,
                FullName = created.FullName,
                Email = created.Email,
                Role = created.Role,
                Department = created.Department,
                CreatedAtUtc = created.CreatedAtUtc
            };
        }

        public async Task<IReadOnlyList<EmployeeResponse>> GetAllAsync()
        {
            var employees = await _repo.GetAllAsync();
            return employees.Select(e => new EmployeeResponse
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                Role = e.Role,
                Department = e.Department,
                CreatedAtUtc = e.CreatedAtUtc
            }).ToList();
        }
    }
}
