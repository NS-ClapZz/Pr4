using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace GmwogShop.Wpf
{
    public static class ImageHelper
    {
        public static BitmapImage LoadProductImage(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Products", fileName);
            if (!File.Exists(path))
                return null;

            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.DecodePixelWidth = 300;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch
            {
                return null;
            }
        }
    }
}
