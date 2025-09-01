using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;

namespace SistemaReciclajeFront.Pages.MATERIALES
{
    public class EditModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public Material Material { get; set; } = new Material();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/materiales/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Material = await response.Content.ReadFromJsonAsync<Material>() ?? new Material();
                    return Page();
                }
                return NotFound("Material no encontrado");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Error al cargar el material");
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
                var response = await _httpClient.PutAsJsonAsync($"api/materiales/{Material.Id}", Material);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Material actualizado exitosamente.";
                    return RedirectToPage("Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al actualizar el material");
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