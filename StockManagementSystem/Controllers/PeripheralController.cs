using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Models;
using StockManagementSystem.Repository;
using System.Threading.Tasks;

namespace StockManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeripheralController : ControllerBase
    {
        private readonly IPeripheralRepository _peripheralRepository;
        public PeripheralController(IPeripheralRepository repo) {

            _peripheralRepository=repo;
        }

        [HttpGet]
        public IActionResult GetAll() { 
        

            var p=_peripheralRepository.GetPeripherals();
               return Ok(p); 
        
        }

        [HttpGet("GetById/{id}")]

        public async Task<IActionResult> GetById(int id)
        {
            var existing = await _peripheralRepository.GetPeripheralById(id);
            if (existing != null)
                return Ok(existing);

            else { return NotFound(); }
        }

        [HttpPut("Update/{id}")]

        public async Task<IActionResult> Update(int id, [FromBody] Peripheral peripheral)
        {

            if (peripheral == null) return BadRequest("Object is null");
            var existing = await _peripheralRepository.GetPeripheralById(id);
            if (existing != null)
            {
              var p=  await _peripheralRepository.UpadtePeripheral(peripheral);
                return Ok(p);
            }

            return NotFound();

        }

        [HttpPost]
        public async Task<IActionResult> CreatePeripheral([FromBody] Peripheral peripheral)
        {
            if (peripheral == null)
                throw new ArgumentNullException("Object is null");

            var existing = await _peripheralRepository.GetPeripheralById(peripheral.Id);
            if (existing != null)
                return BadRequest("Already Exists");

            var createdPeripheral = await _peripheralRepository.CreatePeripheral(peripheral); // ✅ Await here
            return Ok(createdPeripheral);
        }

        [HttpDelete("Delete/{id}")]

        public async Task<IActionResult> DeletePeripheral(int id)
        {
            var existing = await _peripheralRepository.GetPeripheralById(id);
            if (existing != null)
            {
              var p=  await _peripheralRepository.DeletePeripheralById(id);
                if (p)
                {
                    return Ok("Deleted Successfully!!!");
                }
                else
                {
                   return BadRequest("SomeThing is Wrong");
                }
            }

            else
            {
                return NotFound("Not Found");
            }
               
        }

    }
}
