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

        public IActionResult Index()
        {
            var contracts = _context.Contracts.ToList();
            return View(contracts);
        }
        public IActionResult Create()
        {
            var contracts = _context.Contracts
         .Select(c => new
         {
             c.ContractId,
             Display = "Contract #" + c.ContractId + " (" + c.Status + ")"
         })
         .ToList();

            ViewBag.Contracts = new SelectList(contracts, "ContractId", "Display");

            return View();
        }
        }
}