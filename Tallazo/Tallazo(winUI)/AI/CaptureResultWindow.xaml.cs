// Dependencias entre checkboxes
using Microsoft.UI.Xaml;
using System;
public sealed partial class CaptureResultWindow {
    private void chkCopyLink_Checked(object sender, RoutedEventArgs e)
    {
        chkUpload.IsChecked = true; // 5 marca 4
    }

    private void chkCopyPath_Checked(object sender, RoutedEventArgs e)
    {
        if (!chkSaveAuto.IsChecked && !chkSaveAs.IsChecked)
            chkSaveAuto.IsChecked = true; // 6 marca 2
    }

    private async void btnProcess_Click(object sender, RoutedEventArgs e)
    {
        var bitmap = CurrentBitmap; // Bitmap capturado

        // 1. Copiar Portapapeles
        if (chkCopyImage.IsChecked == true) await ClipboardHelper.SetImageAsync(bitmap);

        // 2. Guardado Automático
        if (chkSaveAuto.IsChecked == true)
        {
            var path = $"Pictures\\Capturas\\captura_{DateTime.Now:ddMMyyyy-HHmmss}.png";
            await SaveFileAsync(bitmap, path);
        }

        // 3. Guardar Como
        if (chkSaveAs.IsChecked == true)
        {
            var file = await PickSaveFileAsync();
            if (file != null) await SaveFileAsync(bitmap, file.Path);
        }

        // 4. Crear Link (Upload)
        string? url = null;
        if (chkUpload.IsChecked == true)
        {
            url = await UploadService.UploadAsync(bitmap); // API HTTPS
        }

        // 5. Copiar Link
        if (chkCopyLink.IsChecked == true && url != null)
            await Clipboard.SetTextAsync(url);

        // 6. Copiar Ruta
        if (chkCopyPath.IsChecked == true && chkSaveAuto.IsChecked == true)
            await Clipboard.SetTextAsync(LocalPath);

        // 7. Editar
        if (chkEdit.IsChecked == true)
        {
            var editor = new EditCaptureWindow(bitmap);
            editor.Activate();
        }

        // 8 & 9. Abrir/Editar Con
        if (chkOpenWith.IsChecked == true) LaunchApp(Config.AppOpenWith, LocalPath);
        if (chkEditWith.IsChecked == true) LaunchApp(Config.AppEditWith, LocalPath);

        // 10. Nueva Captura vs Cerrar
        if (chkNewCapture.IsChecked == true)
        {
            this.Close();
            App.Instance.StartCaptureFlow(); // Reiniciar flujo
        }
        else
        {
            this.Close(); // Cierra app si es ventana principal o vuelve a main
        }
    }
}