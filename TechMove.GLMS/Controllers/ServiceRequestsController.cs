using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.GLMS.Data;
using TechMove.GLMS.Models;
using TechMove.GLMS.Services;

namespace TechMove.GLMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(AppDbContext context, CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }


        public IActionResult Index()
        {
            var requests = _context.ServiceRequests.ToList();
            return View(requests);
        }


        public IActionResult Create()
        {
            LoadContractsDropdown();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var contract = _context.Contracts.FirstOrDefault(c => c.ContractId == request.ContractId);

            if (contract == null || contract.Status == "Expired" || contract.Status == "On Hold")
            {
                ModelState.AddModelError("", "Cannot create a service request for an expired or on-hold contract.");
                LoadContractsDropdown();
                return View(request);
            }

            request.LocalCost = await _currencyService.ConvertUsdToZar(request.Cost);

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var request = _context.ServiceRequests.FirstOrDefault(r => r.ServiceRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        public IActionResult Edit(int id)
        {
            var request = _context.ServiceRequests.Find(id);

            if (request == null)
            {
                return NotFound();
            }

            LoadContractsDropdown();
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequest request)
        {
            if (id != request.ServiceRequestId)
            {
                return NotFound();
            }

            var contract = _context.Contracts.FirstOrDefault(c => c.ContractId == request.ContractId);

            if (contract == null || contract.Status == "Expired" || contract.Status == "On Hold")
            {
                ModelState.AddModelError("", "Cannot update a service request for an expired or on-hold contract.");
                LoadContractsDropdown();
                return View(request);
            }


            request.LocalCost = await _currencyService.ConvertUsdToZar(request.Cost);

            _context.ServiceRequests.Update(request);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var request = _context.ServiceRequests.FirstOrDefault(r => r.ServiceRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request != null)
            {
                _context.ServiceRequests.Remove(request);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void LoadContractsDropdown()
        {
            ViewBag.Contracts = _context.Contracts
                .Where(c => c.Status == "Active")
                .Select(c => new SelectListItem
                {
                    Value = c.ContractId.ToString(),
                    Text = "Contract #" + c.ContractId + " | Status: " + c.Status
                })
                .ToList();
        }
    }
}