using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;

namespace SistemaReciclajeFront.Pages.PUNTOSVERDES
{
    public class EditModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public PuntoVerde PuntoVerde { get; set; } = new PuntoVerde();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/puntosverdes/{id}");
                if (response.IsSuccessStatusCode)
                {
                    PuntoVerde = await response.Content.ReadFromJsonAsync<PuntoVerde>() ?? new PuntoVerde();
                    return Page();
                }
                return NotFound("Punto verde no encontrado");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Error al cargar el punto verde");
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/puntosverdes/{PuntoVerde.Id}", PuntoVerde);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Punto verde actualizado exitosamente.";
                    return RedirectToPage("Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al actualizar el punto verde");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Error de conexión");
            }

            return Page();
        }
    }
}