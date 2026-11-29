using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace GeminiBenefitTool
{
    public partial class MainWindow
    {
        private void UpdateBtn_Click(object sender, RoutedEventArgs e)
        {
            string batPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "atualizar.bat");
            
            if (!File.Exists(batPath))
            {
                // Tentar na pasta pai (se estiver rodando de bin\)
                batPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "atualizar.bat");
                batPath = Path.GetFullPath(batPath);
            }

            if (!File.Exists(batPath))
            {
                MessageBox.Show(this,
                    "Arquivo atualizar.bat nao encontrado.\nCertifique-se de que o projeto foi clonado via Git.",
                    "Atualizar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = batPath,
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(batPath)
                };
                Process.Start(psi);
                AppendLog("Verificacao de atualizacao iniciada...");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Erro ao iniciar atualizacao: " + ex.Message,
                    "Erro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ClearLogBtn_Click(object sender, RoutedEventArgs e)
        {
            LogTextBox.Clear();
        }

        private void OpenBrowserBtn_Click(object sender, RoutedEventArgs e)
        {
            string url = RedeemUrlBox.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Erro ao abrir navegador: " + ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
