using Banking.Applications.DTOs;
using Banking.Applications.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Banking.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankingController : ControllerBase
    {
        private readonly IBankingService service;

        public BankingController(IBankingService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                return Ok(service.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var banking = service.GetById(id);
                if (banking == null) return NotFound("Account not found");
                return Ok(banking);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Create(CreateBankingDto dto)
        {
            try
            {
                var banking = service.Create(dto);
                return CreatedAtAction(nameof(GetById), new { id = banking.Id }, banking);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateBankingDto dto)
        {
            try
            {
                if (!service.Update(id, dto)) return NotFound("Account not found");
                return Ok("Account updated");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!service.Delete(id)) return NotFound("Account not found");
                return Ok("Account deleted");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}



