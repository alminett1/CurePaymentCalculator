using CurePaymentCalculator.Data;
using CurePaymentCalculator.Models;
using CurePaymentCalculator.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CurePaymentCalculator.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/cases")]
    public class CasesApiController : ControllerBase
    {
        //Class Variables
        private readonly CureDbContext _db;
        private readonly InterestCalculator _calculator;

        //Constructor
        public CasesApiController(CureDbContext db, InterestCalculator calculator)
        {
            _db = db;
            _calculator = calculator;
        }

        //GET: /api/cases
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cases = await _db.CureCases
                .OrderByDescending(c => c.Payday)
                .ToListAsync();
            return Ok(cases.Select(ToJson));
        }

        //GET: /api/cases/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cureCase = await _db.CureCases.FindAsync(id);
            if (cureCase is null) return NotFound();
            return Ok(ToJson(cureCase));
        }

        //The fields to return, including the calculated interest
        private object ToJson(CureCase c) => new
        {
            c.Id,
            c.EmployeeName,
            c.Classification,
            c.RequiredRate,
            c.PaidRate,
            c.HoursWorked,
            c.Payday,
            c.CurePaymentDate,
            c.DaysLate,
            c.Underpayment,
            Interest = _calculator.GetInterest(c),
            CurePayment = _calculator.GetCurePayment(c)
        };
    }
}
