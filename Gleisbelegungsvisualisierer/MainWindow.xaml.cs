using Gleisbelegungsvisualisierer.Model;
using Gleisbelegungsvisualisierer.XML_Structure;
using Gleisbelegungsvisualisierer.VisualisationElements;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace Gleisbelegungsvisualisierer
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            SettingController = new SettingController();

            UserSettings settings = SettingController.DeserializeSettingsFromFile();

            List<OperatingSite> osList = settings.OperatingSites.OrderBy(os => os.Name).ToList();
            ObservableCollection<OperatingSite>  operatingSites = new ObservableCollection<OperatingSite>(osList);
            ObservableCollection<string>  pathsToTimetableFolder = new ObservableCollection<string>(settings.PathsToTimetableFolder);
            var colorConfigs = (settings.TrainColorConfigurations?.Count > 0)
                ? settings.TrainColorConfigurations
                : Model.TrainColorPalette.CreateDefaultConfigurations();
            ObservableCollection<Model.TrainColorConfiguration> trainColorConfigurations = new ObservableCollection<Model.TrainColorConfiguration>(colorConfigs.OrderBy(c => c.TrainType, StringComparer.OrdinalIgnoreCase));

            MainMenu = new MainMenu(operatingSites, pathsToTimetableFolder);
            Visualisation = new Visualisation(operatingSites);
            TrainColorConfigTab = new TrainColorConfiguration(trainColorConfigurations);
            Visualisation.DataContext = MainMenu;

            Model.TrainColorPalette.SetUserConfigurations(trainColorConfigurations.ToList());

            // Subscribe to color changes to refresh visualization
            TrainColorConfigTab.ColorsChanged += OnTrainColorsChanged;

            MainmenuTab.Content = MainMenu;
            VisualisationTab.Content = Visualisation;
            TrainColorConfigurationTab.Content = TrainColorConfigTab;
        }

        private MainMenu MainMenu { get; }
        private Visualisation Visualisation { get; }
        private TrainColorConfiguration TrainColorConfigTab { get; }
        private SettingController SettingController { get; }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            UserSettings settings = new UserSettings(MainMenu.OperatingSites.ToList(), MainMenu.PathsToTimetableFolder.ToList(), TrainColorConfigTab.TrainColorConfigurations.ToList());
            SettingController.SerializeSettingsToFile(settings);
        }

        private void OnTrainColorsChanged(object sender, EventArgs e)
        {
            Model.TrainColorPalette.SetUserConfigurations(TrainColorConfigTab.TrainColorConfigurations.ToList());
            Visualisation?.RefreshCurrentVisualisation();
        }
    }
}
