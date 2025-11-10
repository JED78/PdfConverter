using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.Storage;
using PdfConverter.BussinesLogic;

namespace PdfConverter
{
    public partial class MainPage : ContentPage
    {
        public string InputPath;
        public MainPage()
        {
            InitializeComponent();
        }

        async void SeleccionarFicheroBtn_Clicked(object? sender, EventArgs e)
        {
            try
            {
                var resultado = await FilePicker.PickAsync(new PickOptions { PickerTitle = "Selecciona un archivo" });
                if (resultado == null)
                    return;

                // Abrir stream del archivo seleccionado
                using var sourceStream = await resultado.OpenReadAsync();
                var nombreArchivo = resultado.FileName;

                // 1) Copiar a almacenamiento privado de la app (sin permisos)
                InputPath = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);
                using (var destStream = File.Create(InputPath))
                    await sourceStream.CopyToAsync(destStream);

                await DisplayAlertAsync("Guardado interno", $"Copiado a: {InputPath}", "OK");


            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }

        async void AlmacenarFicheroBtn_Clicked(object? sender, EventArgs e)
        {
            string rutaAlmacenadoFicheroConvertido = await SyncfusionConverterService.ConvertToPdfAsync(InputPath);

            await DisplayAlertAsync("Conversión completada", $"Archivo PDF guardado en: {rutaAlmacenadoFicheroConvertido}", "OK");

            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(rutaAlmacenadoFicheroConvertido)
            });
        }

    }
}
