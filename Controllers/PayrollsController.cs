using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcApp.Data;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class PayrollsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PayrollsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payrolls
        public async Task<IActionResult> Index()
        {
            var payrolls = await _context.Payrolls
                .Include(p => p.Employee)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
            return View(payrolls);
        }

        // GET: Payrolls/Create
        public IActionResult Create(int? employeeId)
        {
            ViewBag.Employees = new SelectList(_context.Employees, "EmployeeId", "FullName", employeeId);
            if (employeeId.HasValue)
            {
                return View(new Payroll { EmployeeId = employeeId.Value, Date = DateTime.Today });
            }
            return View(new Payroll { Date = DateTime.Today });
        }

        // POST: Payrolls/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payroll payroll)
        {
            // Remove computed fields from validation
            ModelState.Remove("Employee");

            if (ModelState.IsValid)
            {
                // Get employee's daily rate to compute Gross Pay
                var employee = await _context.Employees.FindAsync(payroll.EmployeeId);
                if (employee == null) return NotFound();

                payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
                payroll.NetPay = payroll.GrossPay - payroll.Deduction;

                if (payroll.NetPay < 0)
                {
                    ModelState.AddModelError("Deduction", "Deduction cannot be greater than Gross Pay.");
                    ViewBag.Employees = new SelectList(_context.Employees, "EmployeeId", "FullName", payroll.EmployeeId);
                    return View(payroll);
                }

                _context.Add(payroll);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Employees = new SelectList(_context.Employees, "EmployeeId", "FullName", payroll.EmployeeId);
            return View(payroll);
        }

        // GET: Payrolls/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null) return NotFound();

            ViewBag.Employees = new SelectList(_context.Employees, "EmployeeId", "FullName", payroll.EmployeeId);
            return View(payroll);
        }

        // POST: Payrolls/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Payroll payroll)
        {
            if (id != payroll.PayrollId) return NotFound();

            ModelState.Remove("Employee");

            if (ModelState.IsValid)
            {
                try
                {
                    var employee = await _context.Employees.FindAsync(payroll.EmployeeId);
                    if (employee == null) return NotFound();

                    payroll.GrossPay = payroll.DaysWorked * employee.DailyRate;
                    payroll.NetPay = payroll.GrossPay - payroll.Deduction;

                    if (payroll.NetPay < 0)
                    {
                        ModelState.AddModelError("Deduction", "Deduction cannot be greater than Gross Pay.");
                        ViewBag.Employees = new SelectList(_context.Employees, "EmployeeId", "FullName", payroll.EmployeeId);
                        return View(payroll);
                    }

                    _context.Update(payroll);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Payrolls.Any(p => p.PayrollId == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Employees = new SelectList(_context.Employees, "EmployeeId", "FullName", payroll.EmployeeId);
            return View(payroll);
        }

        // GET: Payrolls/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var payroll = await _context.Payrolls
                .Include(p => p.Employee)
                .FirstOrDefaultAsync(m => m.PayrollId == id);
            if (payroll == null) return NotFound();
            return View(payroll);
        }

        // POST: Payrolls/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll != null)
            {
                _context.Payrolls.Remove(payroll);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Payrolls/EmployeePayroll/5
        public async Task<IActionResult> EmployeePayroll(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            var payrolls = await _context.Payrolls
                .Where(p => p.EmployeeId == id)
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            ViewBag.Employee = employee;
            return View(payrolls);
        }
    }
}
