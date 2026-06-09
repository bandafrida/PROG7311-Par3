using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.GLMS.Models;
using TechMove.GLMS.Services;

namespace TechMove.GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApiService _apiService;

        public ContractsController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var contracts = await _apiService.GetAsync<Contract>("api/contracts");
            return View(contracts);
        }

        public async Task<IActionResult> Create()
        {
            await LoadClientsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsDropdown();
                return View(contract);
            }

            var response = await _apiService.PostAsync("api/contracts", contract);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Contract could not be created through the API.");
            await LoadClientsDropdown();
            return View(contract);
        }
        public async Task<IActionResult> Details(int id)
        {
            var contract = await _apiService.GetSingleAsync<Contract>($"api/contracts/{id}");

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _apiService.GetSingleAsync<Contract>($"api/contracts/{id}");

            if (contract == null)
                return NotFound();

            await LoadClientsDropdown();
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
                await LoadClientsDropdown();
                return View(contract);
            }

            var response = await _apiService.PutAsync($"api/contracts/{id}", contract);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Contract could not be updated through the API.");
            await LoadClientsDropdown();
            return View(contract);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _apiService.GetSingleAsync<Contract>($"api/contracts/{id}");

            if (contract == null)
                return NotFound();

            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _apiService.DeleteAsync($"api/contracts/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View();
        }

        private async Task LoadClientsDropdown()
        {
            var clients = await _apiService.GetAsync<Client>("api/clients");

            ViewBag.Clients = clients.Select(c => new SelectListItem
            {
                Value = c.ClientId.ToString(),
                Text = c.Name + " | " + c.Region
            }).ToList();
        }
    }
}