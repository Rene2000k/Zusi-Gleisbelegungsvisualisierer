using System.ComponentModel;
using System.Windows.Media;
using System.Xml.Serialization;

namespace Gleisbelegungsvisualisierer.Model
{
    public class TrainColorConfiguration : INotifyPropertyChanged
    {
        public const string DefaultTrainType = "Unknown";
        public const string DefaultColorHex = TrainColorPalette.FallbackColorHex;

        private string _colorHex;

        public event PropertyChangedEventHandler PropertyChanged;

        [XmlAttribute(AttributeName = "TrainType")]
        public string TrainType { get; set; }

        [XmlElement(ElementName = "Color")]
        public string ColorHex
        {
            get => _colorHex;
            set
            {
                if (_colorHex == value) return;
                _colorHex = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ColorHex)));
            }
        }

        public TrainColorConfiguration()
        {
            // Default constructor for XML serialization
        }

        public TrainColorConfiguration(string trainType, string colorHex)
        {
            TrainType = string.IsNullOrWhiteSpace(trainType) ? DefaultTrainType : TrainColorPalette.NormalizeTrainType(trainType);
            _colorHex = string.IsNullOrWhiteSpace(colorHex) ? DefaultColorHex : colorHex.Trim();
        }

        public Color GetColor() => TrainColorPalette.ParseColor(ColorHex);

        public void SetColor(Color color)
        {
            ColorHex = color.ToString();
        }
    }
} 