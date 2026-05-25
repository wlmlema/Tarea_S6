using System.Text.Json;
using Tarea_S6.models;

namespace Tarea_S6.views;

public partial class vEstudiante : ContentPage
{
    public vEstudiante()
    {
        InitializeComponent();
       
        ObtenerEstudiantes();
    }

    private async void ObtenerEstudiantes()
    {
        try
        {
           
            string url = "http://localhost/ws_estudiante/post.php";

            HttpClient client = new HttpClient();
            var respuesta = await client.GetAsync(url);

            if (respuesta.IsSuccessStatusCode)
            {
                var json = await respuesta.Content.ReadAsStringAsync();

               
                var lista = JsonSerializer.Deserialize<List<estudiantes>>(json);

              
                ListaEstudiantes.ItemsSource = lista;
            }
            else
            {
                await DisplayAlert("Error", "No se pudo conectar al servidor", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}