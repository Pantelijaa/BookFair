using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace CommunityHub.Ui.Views.Manager.Windows
{
    public partial class AssemblyReportPreviewWindow : Window
    {
        private readonly string _pdfPath;

        public AssemblyReportPreviewWindow(string pdfPath)
        {
            InitializeComponent();
            _pdfPath = pdfPath;
            FilePathText.Text = pdfPath;
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);

            if (File.Exists(_pdfPath))
            {
                // WebBrowser može prikazati PDF direktno ako je instaliran Adobe Reader plugin,
                // ili ga otvori u Edge/Chrome embedded viewer
                PdfBrowser.Navigate(new Uri(_pdfPath));
            }
        }

        private void OpenFolderButton_Click(object sender, RoutedEventArgs e)
        {
            string? folder = Path.GetDirectoryName(_pdfPath);
            if (folder != null && Directory.Exists(folder))
            {
                // Otvori Explorer i selektuje fajl
                Process.Start("explorer.exe", $"/select,\"{_pdfPath}\"");
            }
        }
    }
}
