using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.BENEFICIOS
{
    public class CanjesModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public CanjesModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public List<CanjeBeneficio> Canjes { get; set; } = new();
        public Usuario? Usuario { get; set; }

        public async Task<IActionResult> OnGetAsync(int userId)
        {
            try
            {
                // Obtener información del usuario
                var usuarioResponse = await _httpClient.GetAsync($"api/usuarios/{userId}");
                if (usuarioResponse.IsSuccessStatusCode)
                {
                    Usuario = await usuarioResponse.Content.ReadFromJsonAsync<Usuario>();
                }

                // Obtener canjes del usuario
                var canjesResponse = await _httpClient.GetAsync($"api/beneficios/canjes/usuario/{userId}");
                if (canjesResponse.IsSuccessStatusCode)
                {
                    Canjes = await canjesResponse.Content.ReadFromJsonAsync<List<CanjeBeneficio>>() ?? new List<CanjeBeneficio>();
                }

                if (Usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                return Page();
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ViewData["ErrorMessage"] = "El servicio API no está disponible.";
                return Page();
            }
            catch (Exception)
            {
                ViewData["ErrorMessage"] = "Error al cargar la información del usuario.";
                return Page();
            }
        }
    }
}