using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.REGISTRORECICLAJE
{
    public class UsuarioModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public UsuarioModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public List<RegistroReciclaje> Registros { get; set; } = new();
        public Usuario? Usuario { get; set; }
        public object? Estadisticas { get; set; }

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

                // Obtener registros del usuario
                var registrosResponse = await _httpClient.GetAsync($"api/registroreciclaje/usuario/{userId}");
                if (registrosResponse.IsSuccessStatusCode)
                {
                    Registros = await registrosResponse.Content.ReadFromJsonAsync<List<RegistroReciclaje>>() ?? new List<RegistroReciclaje>();
                }

                // Obtener estadísticas del usuario
                var estadisticasResponse = await _httpClient.GetAsync($"api/registroreciclaje/estadisticas/usuario/{userId}");
                if (estadisticasResponse.IsSuccessStatusCode)
                {
                    Estadisticas = await estadisticasResponse.Content.ReadFromJsonAsync<object>();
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