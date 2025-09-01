using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.REPORTES
{
    public class UsuariosModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public UsuariosModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public List<Usuario> Usuarios { get; set; } = new();
        public List<RegistroReciclaje> TodosRegistros { get; set; } = new();

        // Estadísticas calculadas
        public int TotalUsuarios { get; set; }
        public int UsuariosActivos { get; set; } // Con al menos 1 registro
        public double TotalKgReciclados { get; set; }
        public int TotalPuntosGenerados { get; set; }
        public double PromedioKgPorUsuario { get; set; }
        public double PromedioPuntosPorUsuario { get; set; }

        public async Task OnGetAsync()
        {
            await CargarDatos();
            CalcularEstadisticas();
        }

        private async Task CargarDatos()
        {
            try
            {
                // Cargar usuarios
                var usuariosResponse = await _httpClient.GetAsync("api/usuarios");
                if (usuariosResponse.IsSuccessStatusCode)
                {
                    Usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>() ?? new List<Usuario>();
                }

                // Cargar todos los registros
                var registrosResponse = await _httpClient.GetAsync("api/registroreciclaje");
                if (registrosResponse.IsSuccessStatusCode)
                {
                    TodosRegistros = await registrosResponse.Content.ReadFromJsonAsync<List<RegistroReciclaje>>() ?? new List<RegistroReciclaje>();
                }
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ViewData["ErrorMessage"] = "El servicio API no está disponible.";
            }
            catch (Exception)
            {
                ViewData["ErrorMessage"] = "Error al cargar los datos para el reporte.";
            }
        }

        private void CalcularEstadisticas()
        {
            TotalUsuarios = Usuarios.Count;
            UsuariosActivos = TodosRegistros.Select(r => r.Id_Usuario).Distinct().Count();
            TotalKgReciclados = TodosRegistros.Sum(r => r.CantidadKg);
            TotalPuntosGenerados = TodosRegistros.Sum(r => r.PuntosObtenidos);

            if (TotalUsuarios > 0)
            {
                PromedioKgPorUsuario = TotalKgReciclados / TotalUsuarios;
                PromedioPuntosPorUsuario = TotalPuntosGenerados / TotalUsuarios;
            }
        }
    }
}