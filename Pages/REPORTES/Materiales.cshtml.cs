using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.REPORTES
{
    public class MaterialesModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public MaterialesModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public List<Material> Materiales { get; set; } = new();
        public List<RegistroReciclaje> Registros { get; set; } = new();

        // Estadísticas por material
        public Dictionary<int, MaterialStats> EstadisticasPorMaterial { get; set; } = new();
        public double TotalKgGlobal { get; set; }
        public int TotalRegistrosGlobal { get; set; }
        public int TotalPuntosGlobal { get; set; }

        public async Task OnGetAsync()
        {
            await CargarDatos();
            CalcularEstadisticas();
        }

        private async Task CargarDatos()
        {
            try
            {
                var materialesResponse = await _httpClient.GetAsync("api/materiales");
                if (materialesResponse.IsSuccessStatusCode)
                {
                    Materiales = await materialesResponse.Content.ReadFromJsonAsync<List<Material>>() ?? new List<Material>();
                }

                var registrosResponse = await _httpClient.GetAsync("api/registroreciclaje");
                if (registrosResponse.IsSuccessStatusCode)
                {
                    Registros = await registrosResponse.Content.ReadFromJsonAsync<List<RegistroReciclaje>>() ?? new List<RegistroReciclaje>();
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
            TotalKgGlobal = Registros.Sum(r => r.CantidadKg);
            TotalRegistrosGlobal = Registros.Count;
            TotalPuntosGlobal = Registros.Sum(r => r.PuntosObtenidos);

            foreach (var material in Materiales)
            {
                var registrosMaterial = Registros.Where(r => r.Id_Material == material.Id).ToList();

                EstadisticasPorMaterial[material.Id] = new MaterialStats
                {
                    Material = material,
                    TotalKg = registrosMaterial.Sum(r => r.CantidadKg),
                    TotalRegistros = registrosMaterial.Count,
                    TotalPuntos = registrosMaterial.Sum(r => r.PuntosObtenidos),
                    UsuariosUnicos = registrosMaterial.Select(r => r.Id_Usuario).Distinct().Count(),
                    PromedioKgPorRegistro = registrosMaterial.Any() ? registrosMaterial.Average(r => r.CantidadKg) : 0,
                    PorcentajeDelTotal = TotalKgGlobal > 0 ? (registrosMaterial.Sum(r => r.CantidadKg) / TotalKgGlobal * 100) : 0
                };
            }
        }
    }

    public class MaterialStats
    {
        public Material? Material { get; set; }
        public double TotalKg { get; set; }
        public int TotalRegistros { get; set; }
        public int TotalPuntos { get; set; }
        public int UsuariosUnicos { get; set; }
        public double PromedioKgPorRegistro { get; set; }
        public double PorcentajeDelTotal { get; set; }
    }
}