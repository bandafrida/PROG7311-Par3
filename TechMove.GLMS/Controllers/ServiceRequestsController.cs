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

        // ✅ GET: ServiceRequests
        public IActionResult Index()
        {
            var requests = _context.ServiceRequests.ToList();
            return View(requests);
        }

        // ✅ GET: Create
        public IActionResult Create()
        {
            ViewBag.Contracts = new SelectList(_context.Contracts, "ContractId", "ContractId");
            return View();
        }

        // ✅ POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            var contract = _context.Contracts
                .FirstOrDefault(c => c.ContractId == request.ContractId);

            // 🔴 BUSINESS RULE
            if (contract == null ||
                contract.Status == "Expired" ||
                contract.Status == "On Hold")
            {
                ModelState.AddModelError("",
                    "Cannot create service request for inactive contract.");

                ViewBag.Contracts = new SelectList(_context.Contracts, "ContractId", "ContractId");
                return View(request);
            }

            // 💰 Currency Conversion
            request.LocalCost = await _currencyService.ConvertUsdToZar(request.Cost);

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}