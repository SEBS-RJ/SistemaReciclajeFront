using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.REGISTRORECICLAJE
{
    public class CreateModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public RegistroReciclaje Registro { get; set; } = new RegistroReciclaje
        {
            Fecha = DateTime.Now
        };

        public List<Usuario> Usuarios { get; set; } = new();
        public List<Material> Materiales { get; set; } = new();
        public List<PuntoVerde> PuntosVerdes { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            await CargarDatos();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CargarDatos();
                return Page();
            }

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/REGISTRORECICLAJE", Registro);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Registro de reciclaje creado exitosamente.";
                    return RedirectToPage("/Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error de validación: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el registro");
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(string.Empty, "No se pudo conectar con el servidor");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado");
            }

            await CargarDatos();
            return Page();
        }

        private async Task CargarDatos()
        {
            try
            {
                // Cargar usuarios
                var usuariosResponse = await _httpClient.GetAsync("api/USUARIOS");
                if (usuariosResponse.IsSuccessStatusCode)
                {
                    Usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>() ?? new List<Usuario>();
                }

                // Cargar materiales
                var materialesResponse = await _httpClient.GetAsync("api/MATERIALES");
                if (materialesResponse.IsSuccessStatusCode)
                {
                    Materiales = await materialesResponse.Content.ReadFromJsonAsync<List<Material>>() ?? new List<Material>();
                }

                // Cargar puntos verdes
                var puntosResponse = await _httpClient.GetAsync("api/PUNTOSVERDES");
                if (puntosResponse.IsSuccessStatusCode)
                {
                    PuntosVerdes = await puntosResponse.Content.ReadFromJsonAsync<List<PuntoVerde>>() ?? new List<PuntoVerde>();
                }
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException)
            {
                ModelState.AddModelError(string.Empty, "El servicio API no está disponible.");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Error al cargar los datos necesarios.");
            }
        }
    }
}