using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities.HR
{
    public class Employee : AuditableEntity
    {
        public string FirstName {  get; private set; }
        public string LastName { get; private set; }

        public string Email { get; private set; }
        public string? PhoneNumber { get; private set; }


        public Guid DepartmentId { get; private set; } 
        public Guid? ManagerId { get; private set; }  
        public string JobTitle { get; private set; }
        public DateTime JoinDate { get; private set; }
        public EmployeeStatus Status { get; private set; }

        public Money Salary { get; private set; }

        public Employee()
        {
        }

        public Employee(string firstname , string lastname , string email ,Guid departmentId, EmployeeStatus status , Money money)
        {
            FirstName = firstname;
            LastName = lastname;
            Email = email;
            DepartmentId = departmentId;
            Status = status;
            Salary = money;
        }
        public void UpdateSalary(Money newSalary)
        {     
            Salary = newSalary;
            UpdateTimestamp();
        }
    }
}
