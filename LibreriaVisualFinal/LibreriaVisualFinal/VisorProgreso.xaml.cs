using System.Windows;
using System.Windows.Controls;

namespace LibreriaVisualFinal
{
    public partial class VisorProgreso : UserControl
    {
        public static readonly DependencyProperty MensajeAccionProperty =
            DependencyProperty.Register("MensajeAccion", typeof(string), typeof(VisorProgreso), new PropertyMetadata("Esperando acción..."));

        public string MensajeAccion
        {
            get { return (string)GetValue(MensajeAccionProperty); }
            set { SetValue(MensajeAccionProperty, value); }
        }

        public static readonly DependencyProperty ProgresoValorProperty =
            DependencyProperty.Register("ProgresoValor", typeof(double), typeof(VisorProgreso), new PropertyMetadata(0.0));

        public double ProgresoValor
        {
            get { return (double)GetValue(ProgresoValorProperty); }
            set { SetValue(ProgresoValorProperty, value); }
        }

        public VisorProgreso()
        {
            InitializeComponent();
        }
    }
}