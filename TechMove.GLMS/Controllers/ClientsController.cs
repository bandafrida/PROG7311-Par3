using Microsoft.AspNetCore.Mvc;
using TechMove.GLMS.Models;
using TechMove.GLMS.Services;

namespace TechMove.GLMS.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApiService _apiService;

        public ClientsController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _apiService.GetAsync<Client>("api/clients");
            return View(clients);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            var response = await _apiService.PostAsync("api/clients", client);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Client could not be created through the API.");
            return View(client);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = await _apiService.GetSingleAsync<Client>($"api/clients/{id}");

            if (client == null)
                return NotFound();

            return View(client);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = await _apiService.GetSingleAsync<Client>($"api/clients/{id}");

            if (client == null)
                return NotFound();

            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.ClientId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(client);

            var response = await _apiService.PutAsync($"api/clients/{id}", client);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Client could not be updated through the API.");
            return View(client);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = await _apiService.GetSingleAsync<Client>($"api/clients/{id}");

            if (client == null)
                return NotFound();

            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _apiService.DeleteAsync($"api/clients/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View();
        }
    }
}