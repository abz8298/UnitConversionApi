namespace UnitConversionApi.Converters;

/// <summary>
/// Defines how a unit is converted. Linear units use factor/offset relative to a base unit.
/// Non-linear units (e.g. temperature) can override with custom delegates.
/// </summary>
public record UnitDefinition(
    string Name,
    string Category,
    IReadOnlyList<string> Aliases,
    // For linear conversions: value_in_base = (value * Factor) + Offset
    double Factor = 1.0,
    double Offset = 0.0,
    // Optional custom converters for non-linear scales (e.g. temperature)
    Func<double, double>? ToBase = null,
    Func<double, double>? FromBase = null
);

/// <summary>
/// Central registry of all supported units, organised by category.
/// Adding a new unit only requires adding an entry here — no other code changes needed.
/// </summary>
public static class UnitRegistry
{
    private static readonly List<UnitDefinition> _units = new()
    {
        // ── LENGTH (base: meters) ───────────────────────────────────────────
        new("meter",      "Length", ["m", "meters", "metre", "metres"],             Factor: 1.0),
        new("kilometer",  "Length", ["km", "kilometers", "kilometres"],              Factor: 1000.0),
        new("centimeter", "Length", ["cm", "centimeters", "centimetres"],            Factor: 0.01),
        new("millimeter", "Length", ["mm", "millimeters", "millimetres"],            Factor: 0.001),
        new("mile",       "Length", ["mi", "miles"],                                 Factor: 1609.344),
        new("yard",       "Length", ["yd", "yards"],                                 Factor: 0.9144),
        new("foot",       "Length", ["ft", "feet"],                                  Factor: 0.3048),
        new("inch",       "Length", ["in", "inches"],                                Factor: 0.0254),
        new("nautical mile", "Length", ["nmi", "nauticalmile", "nauticalmiles"],     Factor: 1852.0),

        // ── WEIGHT / MASS (base: kilograms) ────────────────────────────────
        new("kilogram",  "Weight", ["kg", "kilograms", "kilos"],                     Factor: 1.0),
        new("gram",      "Weight", ["g", "grams"],                                   Factor: 0.001),
        new("milligram", "Weight", ["mg", "milligrams"],                             Factor: 0.000001),
        new("pound",     "Weight", ["lb", "lbs", "pounds"],                          Factor: 0.45359237),
        new("ounce",     "Weight", ["oz", "ounces"],                                 Factor: 0.028349523125),
        new("ton",       "Weight", ["tonne", "tonnes", "metric ton", "metric tons"], Factor: 1000.0),
        new("stone",     "Weight", ["st", "stones"],                                 Factor: 6.35029318),

        // ── TEMPERATURE (non-linear — uses custom delegates, base: Celsius) ─
        new("celsius",    "Temperature", ["c", "°c", "degc", "centigrade"],
            ToBase:   v => v,
            FromBase: v => v),

        new("fahrenheit", "Temperature", ["f", "°f", "degf"],
            ToBase:   v => (v - 32.0) * 5.0 / 9.0,
            FromBase: v => v * 9.0 / 5.0 + 32.0),

        new("kelvin",     "Temperature", ["k", "kelvins"],
            ToBase:   v => v - 273.15,
            FromBase: v => v + 273.15),

        // ── VOLUME (base: liters) ──────────────────────────────────────────
        new("liter",       "Volume", ["l", "liters", "litre", "litres"],             Factor: 1.0),
        new("milliliter",  "Volume", ["ml", "milliliters", "millilitres"],           Factor: 0.001),
        new("cubic meter", "Volume", ["m3", "m³", "cubic meters", "cubic metres"],  Factor: 1000.0),
        new("gallon",      "Volume", ["gal", "gallons", "us gallon", "us gallons"],  Factor: 3.785411784),
        new("quart",       "Volume", ["qt", "quarts"],                               Factor: 0.946352946),
        new("pint",        "Volume", ["pt", "pints"],                                Factor: 0.473176473),
        new("fluid ounce", "Volume", ["fl oz", "fluid ounces", "floz"],              Factor: 0.0295735296),
        new("cup",         "Volume", ["cups"],                                       Factor: 0.2365882365),
        new("tablespoon",  "Volume", ["tbsp", "tablespoons"],                        Factor: 0.0147867648),
        new("teaspoon",    "Volume", ["tsp", "teaspoons"],                           Factor: 0.0049289216),

        // ── SPEED (base: meters per second) ───────────────────────────────
        new("meters per second",     "Speed", ["m/s", "mps"],                        Factor: 1.0),
        new("kilometers per hour",   "Speed", ["km/h", "kmh", "kph"],                Factor: 1.0 / 3.6),
        new("miles per hour",        "Speed", ["mph", "mi/h"],                       Factor: 0.44704),
        new("knot",                  "Speed", ["kn", "knots", "kt"],                 Factor: 0.514444),
    };

    // Build lookup dictionaries once at startup
    private static readonly Dictionary<string, UnitDefinition> _byAlias =
        _units.SelectMany(u => u.Aliases.Append(u.Name),
                          (u, alias) => (alias: alias.ToLowerInvariant(), unit: u))
              .GroupBy(x => x.alias)
              .ToDictionary(g => g.Key, g => g.First().unit);

    /// <summary>
    /// Looks up a unit by its name or any alias (case-insensitive).
    /// Returns null when not found.
    /// </summary>
    public static UnitDefinition? Find(string name) =>
        _byAlias.GetValueOrDefault(name.Trim().ToLowerInvariant());

    /// <summary>Returns all registered units.</summary>
    public static IReadOnlyList<UnitDefinition> All => _units.AsReadOnly();
}
