using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SistemaReciclaje.Models;

namespace SistemaReciclajeFront.Pages.USUARIOS
{
    public class EditModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public EditModel(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        [BindProperty]
        public Usuario Usuario { get; set; } = new Usuario();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/usuarios/{id}");
                if (response.IsSuccessStatusCode)
                {
                    Usuario = await response.Content.ReadFromJsonAsync<Usuario>() ?? new Usuario();
                    return Page();
                }
                return NotFound("Usuario no encontrado");
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Error al cargar el usuario");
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
                var response = await _httpClient.PutAsJsonAsync($"api/usuarios/{Usuario.Id}", Usuario);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Usuario actualizado exitosamente.";
                    return RedirectToPage("Index");
                }

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Error: {errorContent}");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al actualizar el usuario");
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