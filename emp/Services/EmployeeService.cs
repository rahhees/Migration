using emp.Data;
using emp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace emp.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        //get all
        public async Task<List<Emp>> GetAll()
        {
            return await _context.Employeesss.ToListAsync();
        }

        //fetch the specific studet

        public async Task<Emp> GetSpecific(int id)
        {
            return await _context.Employeesss.FindAsync(id);
        }
        //update the employee

        public async Task<Emp> Update(int id,Emp NewStudent)
        {
            var emp = await _context.Employeesss.FindAsync(id);

            if (emp == null) 
                return null;
            emp.EmpName = NewStudent.EmpName;
            emp.Salary = NewStudent.Salary;
        

            await _context.SaveChangesAsync();
            return emp;
        }
        //insert the employee

        public async Task<Emp> Insert (Emp NewEmp)
        {
            _context.Employeesss.Add(NewEmp);
            await _context.SaveChangesAsync();
            return NewEmp;

        }

        //delete the employee
        
        public async Task<bool> Delete(int id)
        {
            var emp = await _context.Employeesss.FindAsync(id);
            if (emp == null)
                return false;
            _context.Employeesss.Remove(emp);
            await _context.SaveChangesAsync();
            return true;
        }

        //filter by salary 

        public async Task<List<Emp>> FilterBySalary (decimal MinSalary)
        {
            return await _context.Employeesss.Where(s => s.Salary >= MinSalary).ToListAsync();
        }
    }
}
