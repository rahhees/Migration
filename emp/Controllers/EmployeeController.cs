using emp.Models;
using emp.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace emp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _values;

        public EmployeeController(EmployeeService values)
        {
            _values = values;
        }
        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            return Ok(await _values.GetAll());
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetSpecific(int id)
        {
            var result = await _values.GetSpecific(id);
            if (result == null)
                return NotFound();
            return Ok(result);

        }
        [HttpPost]

        public async Task<IActionResult> Create(Emp newEmployee)
        {
            var create = await _values.Insert(newEmployee);
            return Ok(create);

        }
        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id,Emp newEmployee)
        {
            var update = await _values.Update(id, newEmployee);

            if (update == null)
            {
                return NotFound();
            }
            return Ok(update);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var delete = await _values.Delete(id);
            if (!delete)
            {
                return NotFound();
            }
            return Ok(delete);
        }
    }
     
    
}
