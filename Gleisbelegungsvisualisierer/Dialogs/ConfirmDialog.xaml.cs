using System.Windows;

namespace Gleisbelegungsvisualisierer.Dialogs
{
    public partial class ConfirmDialog : Window
    {
        public ConfirmDialog(string title, string message)
        {
            InitializeComponent();
            Title = title;
            LabelMessage.Text = message;
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e) => DialogResult = true;
        private void BtnNo_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
