using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        // Propiedades para mostrar estadísticas
        public int TotalUsuarios { get; set; }
        public int TotalPuntosVerdes { get; set; }
        public int TotalMateriales { get; set; }
        public int TotalBeneficios { get; set; }
        public List<Usuario> UsuariosTop { get; set; } = new();

        public async Task OnGetAsync()
        {
            await CargarEstadisticas();
        }

        private async Task CargarEstadisticas()
        {
            try
            {
                // Cargar usuarios y obtener estadísticas
                var usuariosResponse = await _httpClient.GetAsync("api/usuarios");
                if (usuariosResponse.IsSuccessStatusCode)
                {
                    var usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>() ?? new List<Usuario>();
                    TotalUsuarios = usuarios.Count;
                    UsuariosTop = usuarios.OrderByDescending(u => u.PuntosAcumulados).Take(5).ToList();
                }

                // Cargar puntos verdes
                var puntosResponse = await _httpClient.GetAsync("api/puntosverdes");
                if (puntosResponse.IsSuccessStatusCode)
                {
                    var puntos = await puntosResponse.Content.ReadFromJsonAsync<List<PuntoVerde>>() ?? new List<PuntoVerde>();
                    TotalPuntosVerdes = puntos.Count;
                }

                // Cargar materiales
                var materialesResponse = await _httpClient.GetAsync("api/materiales");
                if (materialesResponse.IsSuccessStatusCode)
                {
                    var materiales = await materialesResponse.Content.ReadFromJsonAsync<List<Material>>() ?? new List<Material>();
                    TotalMateriales = materiales.Count;
                }

                // Cargar beneficios
                var beneficiosResponse = await _httpClient.GetAsync("api/beneficios");
                if (beneficiosResponse.IsSuccessStatusCode)
                {
                    var beneficios = await beneficiosResponse.Content.ReadFromJsonAsync<List<Beneficio>>() ?? new List<Beneficio>();
                    TotalBeneficios = beneficios.Count;
                }
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                // Si la API no está disponible, mostrar valores por defecto
                ViewData["ErrorMessage"] = "El servicio API no está disponible. Mostrando datos por defecto.";
            }
            catch (Exception)
            {
                ViewData["ErrorMessage"] = "Error al cargar las estadísticas del sistema.";
            }
        }
    }
}