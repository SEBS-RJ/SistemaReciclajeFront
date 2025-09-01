using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;
using System.Net.Sockets;

namespace SistemaReciclajeFront.Pages.BENEFICIOS
{
    public class CanjeModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public CanjeModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public CanjeBeneficio Canje { get; set; } = new CanjeBeneficio();

        public List<Usuario> Usuarios { get; set; } = new();
        public List<Beneficio> Beneficios { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? beneficioId)
        {
            await CargarDatos();

            if (beneficioId.HasValue)
            {
                Canje.Id_Beneficio = beneficioId.Value;
            }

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
                var response = await _httpClient.PostAsJsonAsync("api/BENEFICIOS/canje", Canje);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Canje realizado exitosamente.";
                    return RedirectToPage("Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al procesar el canje");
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
                var usuariosResponse = await _httpClient.GetAsync("api/USUARIOS");
                if (usuariosResponse.IsSuccessStatusCode)
                {
                    Usuarios = await usuariosResponse.Content.ReadFromJsonAsync<List<Usuario>>() ?? new List<Usuario>();
                }

                var beneficiosResponse = await _httpClient.GetAsync("api/BENEFICIOS");
                if (beneficiosResponse.IsSuccessStatusCode)
                {
                    Beneficios = await beneficiosResponse.Content.ReadFromJsonAsync<List<Beneficio>>() ?? new List<Beneficio>();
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