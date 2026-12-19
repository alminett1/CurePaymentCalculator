using CurePaymentCalculator.Data;
using CurePaymentCalculator.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CurePaymentCalculator.Pages
{
    //Totals for one employee
    public class EmployeeTotal
    {
        public string Employee { get; set; } = string.Empty;
        public int Cases { get; set; }
        public decimal Underpayment { get; set; }
        public decimal Interest { get; set; }
    }

    [Authorize]
    public class AdminModel : PageModel
    {
        private readonly CureDbContext _db;
        private readonly InterestCalculator _calculator;

        public List<EmployeeTotal> Totals { get; set; } = new();

        //Constructor
        public AdminModel(CureDbContext db, InterestCalculator calculator)
        {
            _db = db;
            _calculator = calculator;
        }

        public async Task OnGetAsync()
        {
            var cases = await _db.CureCases.ToListAsync();

            //Add up the cases for each employee
            Totals = cases
                .GroupBy(c => c.EmployeeName)
                .Select(g => new EmployeeTotal
                {
                    Employee = g.Key,
                    Cases = g.Count(),
                    Underpayment = g.Sum(c => c.Underpayment),
                    Interest = g.Sum(c => _calculator.GetInterest(c))
                })
                .OrderBy(t => t.Employee)
                .ToList();
        }
    }
}
