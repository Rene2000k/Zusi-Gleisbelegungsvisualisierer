using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;

namespace Gleisbelegungsvisualisierer.Model
{
    /// <summary>
    /// Single source of truth for train color rules: normalization, built-in defaults,
    /// hex parsing, and color lookup with fallback.
    /// </summary>
    public static class TrainColorPalette
    {
        public const string FallbackColorHex = "#D3D3D3";
        private static readonly Color FallbackColor = Colors.LightGray;

        private static IReadOnlyList<TrainColorConfiguration> _userConfigurations = [];

        /// <summary>
        /// Updates the active user-configured color list. Call this whenever the user saves color changes.
        /// </summary>
        public static void SetUserConfigurations(IReadOnlyList<TrainColorConfiguration> configurations)
            => _userConfigurations = configurations ?? [];

        /// <summary>
        /// Built-in default hex colors keyed by normalized train type name.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> DefaultColorHexByTrainType =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "ICE", "#FF0000" },
                { "IC",  "#FFA500" },
                { "IR",  "#87CEEB" },
                { "RE",  "#90EE90" },
                { "RB",  "#FFFF00" }
            };

        /// <summary>Creates the canonical default list of train color configurations.</summary>
        public static List<TrainColorConfiguration> CreateDefaultConfigurations()
        {
            return DefaultColorHexByTrainType
                .Select(kv => new TrainColorConfiguration(kv.Key, kv.Value))
                .ToList();
        }

        /// <summary>
        /// Normalizes a train type string: trims, collapses internal whitespace, and uppercases.
        /// Returns an empty string for null or whitespace input.
        /// </summary>
        public static string NormalizeTrainType(string trainType)
        {
            if (string.IsNullOrWhiteSpace(trainType))
                return string.Empty;

            return string.Join(" ",
                trainType.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
                .ToUpperInvariant();
        }

        /// <summary>
        /// Parses a hex color string to a WPF Color, returning LightGray on invalid input.
        /// </summary>
        public static Color ParseColor(string colorHex)
        {
            if (string.IsNullOrWhiteSpace(colorHex))
                return FallbackColor;

            try
            {
                return (Color)ColorConverter.ConvertFromString(colorHex);
            }
            catch (FormatException)
            {
                return FallbackColor;
            }
            catch (NotSupportedException)
            {
                return FallbackColor;
            }
        }

        /// <summary>
        /// Parses a hex color string to a SolidColorBrush, using LightGray on invalid input.
        /// </summary>
        public static SolidColorBrush ParseBrush(string colorHex)
            => new SolidColorBrush(ParseColor(colorHex));

        /// <summary>
        /// Returns true if a configuration with the given train type already exists in the collection.
        /// Comparison is normalized (trimmed, uppercased).
        /// </summary>
        public static bool ContainsTrainType(string trainType, IEnumerable<TrainColorConfiguration> configurations)
        {
            string normalized = NormalizeTrainType(trainType);
            return configurations.Any(c =>
                string.Equals(NormalizeTrainType(c.TrainType), normalized, StringComparison.Ordinal));
        }

        /// <summary>
        /// Resolves the display color for a train type using the active user configurations,
        /// falling back to built-in defaults and finally to LightGray.
        /// </summary>
        public static Color ResolveColor(string trainType)
            => ResolveColor(trainType, _userConfigurations);

        /// <summary>
        /// Resolves the display color for a train type by consulting the provided configurations first,
        /// then falling back to built-in defaults, and finally to LightGray.
        /// </summary>
        public static Color ResolveColor(string trainType, IEnumerable<TrainColorConfiguration> configurations)
        {
            string normalized = NormalizeTrainType(trainType);

            if (configurations?.Any() == true)
            {
                var config = configurations.FirstOrDefault(c =>
                    string.Equals(NormalizeTrainType(c.TrainType), normalized, StringComparison.OrdinalIgnoreCase));

                return config != null ? ParseColor(config.ColorHex) : FallbackColor;
            }

            if (DefaultColorHexByTrainType.TryGetValue(normalized, out string defaultHex))
                return ParseColor(defaultHex);

            return FallbackColor;
        }
    }
}
