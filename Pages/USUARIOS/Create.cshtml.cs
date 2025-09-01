using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;

namespace SistemaReciclajeFront.Pages.USUARIOS
{
    public class CreateModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public Usuario Usuario { get; set; } = new Usuario();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/USUARIOS", Usuario);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Usuario registrado exitosamente.";
                    return RedirectToPage("Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error de validación: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al registrar el usuario");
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

            return Page();
        }
    }
}