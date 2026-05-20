using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.GLMS.Data;
using TechMove.GLMS.Models;

namespace TechMove.GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly AppDbContext _context;

        public ContractsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string status, DateTime? startDate, DateTime? endDate)
        {
            var contracts = _context.Contracts.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                contracts = contracts.Where(c => c.Status == status);

            if (startDate.HasValue)
                contracts = contracts.Where(c => c.StartDate >= startDate.Value);

            if (endDate.HasValue)
                contracts = contracts.Where(c => c.EndDate <= endDate.Value);

            if (!contracts.Any())
            {
                ViewBag.Message = "No contracts found matching your search.";
            }

            return View(contracts.ToList());
        }

        public IActionResult Create()
        {
            LoadClientsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                LoadClientsDropdown();
                return View(contract);
            }

            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName).ToLower();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("", "Please Upload a PDF file");
                    LoadClientsDropdown();
                    return View(contract);
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                contract.AgreementFilePath = "/files/" + uniqueFileName;
            }

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var contract = _context.Contracts.Find(id);

            if (contract == null)
                return NotFound();

            LoadClientsDropdown();
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract)
        {
            if (id != contract.ContractId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                LoadClientsDropdown();
                return View(contract);
            }

            _context.Contracts.Update(contract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var contract = _context.Contracts.FirstOrDefault(c => c.ContractId == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        public IActionResult Delete(int id)
        {
            var contract = _context.Contracts.FirstOrDefault(c => c.ContractId == id);

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract != null)
            {
                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void LoadClientsDropdown()
        {
            ViewBag.Clients = _context.Clients
                .Select(c => new SelectListItem
                {
                    Value = c.ClientId.ToString(),
                    Text = c.Name + " | " + c.Region
                })
                .ToList();
        }
    }
}