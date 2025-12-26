using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LibreriaVisualFinal
{
    public class BotonVisual : Button
    {
        static BotonVisual()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(BotonVisual), new FrameworkPropertyMetadata(typeof(BotonVisual)));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            this.Click += BotonVisual_Click;
        }

        private void BotonVisual_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            byte r = (byte)rnd.Next(256);
            byte g = (byte)rnd.Next(256);
            byte b = (byte)rnd.Next(256);

            this.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
        }
    }
}