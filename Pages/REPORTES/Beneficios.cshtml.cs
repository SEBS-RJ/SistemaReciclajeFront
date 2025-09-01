using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.REPORTES
{
    public class BeneficiosModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public BeneficiosModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public List<Beneficio> Beneficios { get; set; } = new();
        public List<CanjeBeneficio> Canjes { get; set; } = new();
        public List<Usuario> Usuarios { get; set; } = new();

        // Estadísticas generales
        public int TotalBeneficios { get; set; }
        public int TotalCanjes { get; set; }
        public int TotalPuntosCanjeados { get; set; }
        public int UsuariosQueHanCanjeado { get; set; }
        public double PromedioCanjesPorUsuario { get; set; }

        // Estadísticas por beneficio
        public Dictionary<int, BeneficioStats> EstadisticasPorBeneficio { get; set; } = new();

        public async Task OnGetAsync()
        {
            await CargarDatos();
            CalcularEstadisticas();
        }

        private async Task CargarDatos()
        {
            try
            {
                var beneficiosResponse = await _httpClient.GetAsync("api/beneficios");
                if (beneficiosResponse.IsSuccessStatusCode)
                {
                    Beneficios = await beneficiosResponse.Content.ReadFromJsonAsync<List<Beneficio>>() ?? new List<Beneficio>();
                }

                var usuariosResponse = await _httpClient.GetAsync("api/usuarios");
                if (usuariosResponse.IsSuccessStatusCode)
                {
                    Usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>() ?? new List<Usuario>();
                }

                // Obtener canjes de todos los usuarios
                foreach (var usuario in Usuarios)
                {
                    var canjesResponse = await _httpClient.GetAsync($"api/beneficios/canjes/usuario/{usuario.Id}");
                    if (canjesResponse.IsSuccessStatusCode)
                    {
                        var canjesUsuario = await canjesResponse.Content.ReadFromJsonAsync<List<CanjeBeneficio>>() ?? new List<CanjeBeneficio>();
                        Canjes.AddRange(canjesUsuario);
                    }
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
            TotalBeneficios = Beneficios.Count;
            TotalCanjes = Canjes.Count;
            TotalPuntosCanjeados = Canjes.Sum(c => c.PuntosUtilizados);
            UsuariosQueHanCanjeado = Canjes.Select(c => c.Id_Usuario).Distinct().Count();
            PromedioCanjesPorUsuario = UsuariosQueHanCanjeado > 0 ? (double)TotalCanjes / UsuariosQueHanCanjeado : 0;

            foreach (var beneficio in Beneficios)
            {
                var canjesBeneficio = Canjes.Where(c => c.Id_Beneficio == beneficio.Id).ToList();

                EstadisticasPorBeneficio[beneficio.Id] = new BeneficioStats
                {
                    Beneficio = beneficio,
                    TotalCanjes = canjesBeneficio.Count,
                    CanjesUtilizados = canjesBeneficio.Count(c => c.Utilizado),
                    CanjesPendientes = canjesBeneficio.Count(c => !c.Utilizado),
                    TotalPuntosUsados = canjesBeneficio.Sum(c => c.PuntosUtilizados),
                    UsuariosUnicos = canjesBeneficio.Select(c => c.Id_Usuario).Distinct().Count(),
                    PopularidadPorcentaje = TotalCanjes > 0 ? (double)canjesBeneficio.Count / TotalCanjes * 100 : 0
                };
            }
        }
    }

    public class BeneficioStats
    {
        public Beneficio? Beneficio { get; set; }
        public int TotalCanjes { get; set; }
        public int CanjesUtilizados { get; set; }
        public int CanjesPendientes { get; set; }
        public int TotalPuntosUsados { get; set; }
        public int UsuariosUnicos { get; set; }
        public double PopularidadPorcentaje { get; set; }
    }
}