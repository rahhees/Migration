using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Tracing;

namespace emp.Models
{
    public class Emp
    {

        public int Id { get; set; }

        public string?EmpName {get;set;}

        public int Salary { get; set; }
    }
}


public class Employee
{ 
    public int Id { get; set; }
    public string Name { get; set; }
    public EmployeeAddress Address { get; set; }
}

public class EmployeeAddress
{
    public  int Id { get; set; }

    public string Location { get; set; }

    public int EmployeeId { get; set; }

    public Employee Employee { get; set; }
}