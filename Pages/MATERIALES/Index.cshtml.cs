using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.MATERIALES
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;
        public List<Material> Materiales { get; set; } = new();

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/MATERIALES");
                if (response.IsSuccessStatusCode)
                {
                    Materiales = await response.Content.ReadFromJsonAsync<List<Material>>() ?? new List<Material>();
                    return Page();
                }
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }
                return StatusCode((int)response.StatusCode);
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ViewData["ErrorMessage"] = "El servicio API no está disponible. Por favor, intente más tarde.";
                return Page();
            }
            catch (Exception)
            {
                ViewData["ErrorMessage"] = "Ocurrió un error al cargar los materiales. Por favor, intente más tarde.";
                return Page();
            }
        }
    }
}