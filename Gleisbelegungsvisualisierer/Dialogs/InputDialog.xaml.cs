using System.Windows;

namespace Gleisbelegungsvisualisierer.Dialogs
{
    public partial class InputDialog : Window
    {
        public string Answer => TxtAnswer.Text;

        public InputDialog(string title, string question)
        {
            InitializeComponent();
            Title = title;
            LabelQuestion.Text = question;
            Loaded += (_, _) => TxtAnswer.Focus();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e) => DialogResult = true;
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
