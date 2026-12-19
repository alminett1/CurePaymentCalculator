using CurePaymentCalculator.Data;
using CurePaymentCalculator.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CurePaymentCalculator.Services;

namespace CurePaymentCalculator.Controllers
{
    [Authorize]
    public class CasesController : Controller
    {
        private readonly CureDbContext _db;
        private readonly InterestCalculator _calculator;
        private readonly ImageService _images;

        //Constructor
        public CasesController(CureDbContext db, InterestCalculator calculator, ImageService images)
        {
            _db = db;
            _calculator = calculator;
            _images = images;
        }

        //GET: /Cases
        public async Task<IActionResult> Index()
        {
            var cases = await _db.CureCases
                .OrderByDescending(c => c.Payday)
                .ToListAsync();
            return View(cases);
        }

        //GET: /Cases/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var cureCase = await _db.CureCases.FindAsync(id);
            if (cureCase is null) return NotFound();
            return View(cureCase);
        }

        //GET: /Cases/Create
        public IActionResult Create() => View();

        //POST: /Cases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CureCase form, IFormFile? payStub)
        {
            CheckCase(form, payStub);
            if (!ModelState.IsValid) return View(form);

            //Save the image if one was chosen
            form.ImageFileName = payStub is null ? null : await _images.SaveAsync(payStub);

            _db.CureCases.Add(form);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //GET: /Cases/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var cureCase = await _db.CureCases.FindAsync(id);
            if (cureCase is null) return NotFound();
            return View(cureCase);
        }

        //POST: /Cases/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CureCase form, IFormFile? payStub)
        {
            if (id != form.Id) return BadRequest();
            CheckCase(form, payStub);
            if (!ModelState.IsValid) return View(form);

            var cureCase = await _db.CureCases.FindAsync(id);
            if (cureCase is null) return NotFound();

            //Copy only the form fields
            cureCase.EmployeeName = form.EmployeeName;
            cureCase.Classification = form.Classification;
            cureCase.RequiredRate = form.RequiredRate;
            cureCase.PaidRate = form.PaidRate;
            cureCase.HoursWorked = form.HoursWorked;
            cureCase.Payday = form.Payday;
            cureCase.CurePaymentDate = form.CurePaymentDate;

            //Replace the image only if a new one was chosen
            var oldImage = cureCase.ImageFileName;
            if (payStub is not null)
                cureCase.ImageFileName = await _images.SaveAsync(payStub);

            await _db.SaveChangesAsync();
            if (payStub is not null) _images.Delete(oldImage);
            return RedirectToAction(nameof(Index));
        }

        //GET: /Cases/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var cureCase = await _db.CureCases.FindAsync(id);
            if (cureCase is null) return NotFound();
            return View(cureCase);
        }

        //POST: /Cases/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cureCase = await _db.CureCases.FindAsync(id);
            if (cureCase is not null)
            {
                _db.CureCases.Remove(cureCase);
                await _db.SaveChangesAsync();
                _images.Delete(cureCase.ImageFileName);
            }
            return RedirectToAction(nameof(Index));
        }

        //Extra checks for the image and for fields that depend on each other
        private void CheckCase(CureCase form, IFormFile? payStub)
        {
            if (payStub is not null)
            {
                var error = _images.Validate(payStub);
                if (error is not null) ModelState.AddModelError(nameof(payStub), error);
            }

            if (form.Payday < _calculator.FirstRateDate)
                ModelState.AddModelError(nameof(form.Payday),
                    $"Payday must be on or after {_calculator.FirstRateDate.ToShortDateString()}.");

            if (form.PaidRate >= form.RequiredRate)
                ModelState.AddModelError(nameof(form.PaidRate),
                    "Paid Rate must be less than the Required Rate.");

            if (form.CurePaymentDate < form.Payday)
                ModelState.AddModelError(nameof(form.CurePaymentDate),
                    "Cure Payment Date cannot be before the Payday.");
        }
    }
}
