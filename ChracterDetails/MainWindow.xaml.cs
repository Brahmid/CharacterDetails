using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ImageViewer
{
    public partial class MainWindow : Window
    {
        string rootFolder = @"C:\Characters"; // ← nastav hlavní složku

        public MainWindow()
        {
            InitializeComponent();
            LoadCharacters();
        }

        void LoadCharacters()
        {
            var dirs = Directory.GetDirectories(rootFolder);

            foreach (var dir in dirs)
            {
                string preview = Path.Combine(dir, "01.png");
                if (!File.Exists(preview))
                    preview = Directory.GetFiles(dir).FirstOrDefault();

                var img = new Image
                {
                    Source = new BitmapImage(new System.Uri(preview)),
                    Width = 80,
                    Height = 80,
                    Margin = new Thickness(5)
                };

                var item = new ListBoxItem
                {
                    Content = img,
                    Tag = dir
                };

                CharacterList.Items.Add(item);
            }
        }

        void CharacterList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CharacterList.SelectedItem is not ListBoxItem item)
                return;

            string dir = item.Tag.ToString();
            ShowImages(dir);
        }

        void ShowImages(string dir)
        {
            ImagePanel.Children.Clear();

            var files = Directory.GetFiles(dir)
                                 .OrderBy(f => f);

            foreach (var file in files)
            {
                var scale = new ScaleTransform(1, 1);

                var img = new Image
                {
                    Source = new BitmapImage(new Uri(file)),
                    Height = 250,
                    Margin = new Thickness(5),
                    RenderTransform = scale,
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    Tag = file
                };

                img.MouseWheel += Image_MouseWheel;
                img.MouseLeftButtonDown += Image_OpenFull;

                ImagePanel.Children.Add(img);
            }
        }

        void Image_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            var img = sender as Image;
            var scale = (ScaleTransform)img.RenderTransform;

            double zoom = e.Delta > 0 ? 0.1 : -0.1;

            scale.ScaleX = Math.Max(0.2, scale.ScaleX + zoom);
            scale.ScaleY = Math.Max(0.2, scale.ScaleY + zoom);

            e.Handled = true;
        }

        void Image_OpenFull(object sender, MouseButtonEventArgs e)
        {
            var img = sender as Image;
            string file = img.Tag.ToString();

            string dir = Path.GetDirectoryName(file);
            string file00 = Path.Combine(dir, "00.png");

            if (!File.Exists(file00))
                return;

            var win = new Window
            {
                Title = "Preview",
                Width = 600,
                Height = 600,
                Content = new Image
                {
                    Source = new BitmapImage(new Uri(file00)),
                    Stretch = Stretch.Uniform
                }
            };

            win.Show();
        }
    }
}