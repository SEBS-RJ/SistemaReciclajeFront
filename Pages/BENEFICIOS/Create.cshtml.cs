using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;

namespace SistemaReciclajeFront.Pages.BENEFICIOS
{
    public class CreateModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public CreateModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public Beneficio Beneficio { get; set; } = new Beneficio();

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
                var response = await _httpClient.PostAsJsonAsync("api/BENEFICIOS", Beneficio);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Beneficio creado exitosamente.";
                    return RedirectToPage("Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error de validación: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el beneficio");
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