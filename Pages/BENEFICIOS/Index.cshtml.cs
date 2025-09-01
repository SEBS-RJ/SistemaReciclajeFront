using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.BENEFICIOS
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;
        public List<Beneficio> Beneficios { get; set; } = new();

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/BENEFICIOS");
                if (response.IsSuccessStatusCode)
                {
                    Beneficios = await response.Content.ReadFromJsonAsync<List<Beneficio>>() ?? new List<Beneficio>();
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
                ViewData["ErrorMessage"] = "Ocurrió un error al cargar los beneficios. Por favor, intente más tarde.";
                return Page();
            }
        }
    }
}