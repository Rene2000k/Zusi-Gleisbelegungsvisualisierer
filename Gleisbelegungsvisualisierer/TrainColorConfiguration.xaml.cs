using Gleisbelegungsvisualisierer.Dialogs;
using Gleisbelegungsvisualisierer.Model;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Gleisbelegungsvisualisierer
{
    /// <summary>
    /// Interaktionslogik für TrainColorConfiguration.xaml
    /// </summary>
    public partial class TrainColorConfiguration : System.Windows.Controls.UserControl
    {
        public TrainColorConfiguration(ObservableCollection<Model.TrainColorConfiguration> trainColorConfigurations)
        {
            InitializeComponent();
            TrainColorConfigurations = trainColorConfigurations;
            ListViewTrainColors.ItemsSource = TrainColorConfigurations;
        }

        public event EventHandler ColorsChanged;

        private void ListViewTrainColors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ButtonDeleteTrainType.IsEnabled = ListViewTrainColors.SelectedItem != null;
        }

        private void ButtonChangeColor_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Model.TrainColorConfiguration config)
            {
                var picker = new ColorPickerDialog(config.ColorHex)
                {
                    Owner = Window.GetWindow(this)
                };

                if (picker.ShowDialog() == true)
                {
                    config.ColorHex = picker.SelectedColorHex;
                    ColorsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void ButtonAddTrainType_Click(object sender, RoutedEventArgs e)
        {
            var inputDialog = new InputDialog("Neuen Zugtyp hinzufügen", "Zugtyp Name:")
            {
                Owner = Window.GetWindow(this)
            };
            if (inputDialog.ShowDialog() == true)
            {
                string trainTypeName = inputDialog.Answer?.Trim();
                if (!string.IsNullOrWhiteSpace(trainTypeName))
                {
                    if (Model.TrainColorPalette.ContainsTrainType(trainTypeName, TrainColorConfigurations))
                    {
                        MessageBox.Show("Ein Zugtyp mit diesem Namen existiert bereits.", "Fehler",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var newConfig = new Model.TrainColorConfiguration(trainTypeName, Model.TrainColorPalette.FallbackColorHex);
                    int insertIndex = TrainColorConfigurations
                        .TakeWhile(c => string.Compare(c.TrainType, newConfig.TrainType, StringComparison.OrdinalIgnoreCase) < 0)
                        .Count();
                    TrainColorConfigurations.Insert(insertIndex, newConfig);
                    ColorsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void ButtonDeleteTrainType_Click(object sender, RoutedEventArgs e)
        {
            if (ListViewTrainColors.SelectedItem is Model.TrainColorConfiguration selectedConfig)
            {
                var dialog = new ConfirmDialog("Zugtyp löschen",
                    $"Möchten Sie den Zugtyp '{selectedConfig.TrainType}' wirklich löschen?")
                {
                    Owner = Window.GetWindow(this)
                };

                if (dialog.ShowDialog() == true)
                {
                    TrainColorConfigurations.Remove(selectedConfig);
                    ColorsChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public ObservableCollection<Model.TrainColorConfiguration> TrainColorConfigurations { get; }
    }
}
