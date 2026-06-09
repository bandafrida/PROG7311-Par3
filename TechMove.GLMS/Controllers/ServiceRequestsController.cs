using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechMove.GLMS.Models;
using TechMove.GLMS.Services;

namespace TechMove.GLMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApiService _apiService;

        public ServiceRequestsController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _apiService.GetAsync<ServiceRequest>("api/servicerequests");
            return View(requests);
        }

        public async Task<IActionResult> Create()
        {
            await LoadContractsDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest request)
        {
            if (!ModelState.IsValid)
            {
                await LoadContractsDropdown();
                return View(request);
            }

            var response = await _apiService.PostAsync("api/servicerequests", request);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Service request could not be created through the API.");
            await LoadContractsDropdown();
            return View(request);
        }

        public async Task<IActionResult> Details(int id)
        {
            var request = await _apiService.GetSingleAsync<ServiceRequest>($"api/servicerequests/{id}");

            if (request == null)
                return NotFound();

            return View(request);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var request = await _apiService.GetSingleAsync<ServiceRequest>($"api/servicerequests/{id}");

            if (request == null)
                return NotFound();

            await LoadContractsDropdown();
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequest request)
        {
            if (id != request.ServiceRequestId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadContractsDropdown();
                return View(request);
            }

            var response = await _apiService.PutAsync($"api/servicerequests/{id}", request);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Service request could not be updated through the API.");
            await LoadContractsDropdown();
            return View(request);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var request = await _apiService.GetSingleAsync<ServiceRequest>($"api/servicerequests/{id}");

            if (request == null)
                return NotFound();

            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _apiService.DeleteAsync($"api/servicerequests/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View();
        }

        private async Task LoadContractsDropdown()
        {
            var contracts = await _apiService.GetAsync<Contract>("api/contracts");

            ViewBag.Contracts = contracts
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