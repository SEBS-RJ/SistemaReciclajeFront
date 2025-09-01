using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.PUNTOSVERDES
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;
        public List<PuntoVerde> PuntosVerdes { get; set; } = new();

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/PUNTOSVERDES");
                if (response.IsSuccessStatusCode)
                {
                    PuntosVerdes = await response.Content.ReadFromJsonAsync<List<PuntoVerde>>() ?? new List<PuntoVerde>();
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
                ViewData["ErrorMessage"] = "Ocurrió un error al cargar los puntos verdes. Por favor, intente más tarde.";
                return Page();
            }
        }
    }
}