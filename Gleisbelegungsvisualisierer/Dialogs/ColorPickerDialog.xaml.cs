using System.Windows;
using System.Windows.Controls;

namespace Gleisbelegungsvisualisierer.Dialogs
{
    public partial class ColorPickerDialog : Window
    {
        public string SelectedColorHex { get; private set; }

        public ColorPickerDialog(string initialColorHex)
        {
            InitializeComponent();
            SelectedColorHex = initialColorHex ?? Model.TrainColorPalette.FallbackColorHex;
            Loaded += (_, _) => ApplyColor(SelectedColorHex);
        }

        private void ApplyColor(string hex)
        {
            SelectedColorHex = hex;
            TxtHex.Text = hex;
            PreviewBorder.Background = Model.TrainColorPalette.ParseBrush(hex);
        }

        private void SwatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string hex)
                ApplyColor(hex);
        }

        private void TxtHex_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = TxtHex.Text?.Trim();
            if (text?.Length == 7 && text.StartsWith("#"))
                PreviewBorder.Background = Model.TrainColorPalette.ParseBrush(text);
        }

        private void BtnApplyHex_Click(object sender, RoutedEventArgs e)
            => ApplyColor(TxtHex.Text?.Trim() ?? SelectedColorHex);

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            SelectedColorHex = TxtHex.Text?.Trim() ?? SelectedColorHex;
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
