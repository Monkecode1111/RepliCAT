using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace RepliCAT
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public string Imagenactual= "Assets/Replicat1.JPG";
        private void TextBox_TextChanged(object? sender, TextChangedEventArgs e)

        {
            Debug.WriteLine(Texto.Text);

            Copia.Text = (Texto.Text);

            string imagen1 = "Assets/Replicat1.JPG";
            string imagen2 = "Assets/Replicat2.JPG";
            if (Imagenactual == imagen1)
            {
                Imagenactual = imagen2;
                Gato.Source = new Bitmap (Imagenactual);

                return;

            }
            if (Imagenactual == imagen2)
            {
                Imagenactual = imagen1;
                Gato.Source = new Bitmap(Imagenactual);

                return;

            }
        }
    }
}