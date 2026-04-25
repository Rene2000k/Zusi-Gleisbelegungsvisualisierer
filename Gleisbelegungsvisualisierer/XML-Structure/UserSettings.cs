using Gleisbelegungsvisualisierer.Model;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Gleisbelegungsvisualisierer.XML_Structure
{
    [XmlRoot("UserSettings")]
    [XmlInclude(typeof(OperatingSite))]
    [XmlInclude(typeof(Model.TrainColorConfiguration))]
    public class UserSettings
    {
        [XmlElement(ElementName = "OperatingSite")]
        public List<OperatingSite> OperatingSites { get; set; }

        [XmlArray(ElementName = "PathsToTimetableFolder")]
        [XmlArrayItem(ElementName = "string")]
        public List<string> PathsToTimetableFolder { get; set; }

        [XmlElement(ElementName = "TrainColorConfiguration")]
        public List<Model.TrainColorConfiguration> TrainColorConfigurations { get; set; }

        public UserSettings(List<OperatingSite> operatingSites, List<string> pathsToTimetableFolder, List<Model.TrainColorConfiguration> trainColorConfigurations = null)
        {
            OperatingSites = operatingSites;
            PathsToTimetableFolder = pathsToTimetableFolder;
            TrainColorConfigurations = trainColorConfigurations ?? GetDefaultTrainColorConfigurations();
        }

        private List<Model.TrainColorConfiguration> GetDefaultTrainColorConfigurations()
            => Model.TrainColorPalette.CreateDefaultConfigurations();

        // For XML serialization
        private UserSettings() { }
    }
}
