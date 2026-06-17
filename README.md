# Unit Conversion API

A RESTful ASP.NET Core 8 Web API for converting numerical values between different units of measurement.

## Features

- Convert values across **Length**, **Temperature**, **Weight/Mass**, **Volume**, and **Speed**
- Accepts both full unit names and common aliases (e.g. `kg`, `kilos`, `kilograms` all work)
- Case-insensitive input
- Interactive Swagger UI included for easy manual testing
- Clean, extensible architecture — adding a new unit requires a single line in `UnitRegistry.cs`

## Supported Categories & Units

| Category    | Example Units                                      |
|-------------|---------------------------------------------------|
| Length      | meter, kilometer, mile, foot, inch, yard, …       |
| Temperature | celsius, fahrenheit, kelvin                       |
| Weight      | kilogram, pound, ounce, ton, stone, …             |
| Volume      | liter, gallon, pint, cup, fluid ounce, …          |
| Speed       | m/s, km/h, mph, knot                              |

Use `GET /api/conversion/units` to retrieve the full list at runtime.

---

## Prerequisites

| Tool         | Minimum Version |
|--------------|----------------|
| .NET SDK     | 8.0            |

Download: <https://dotnet.microsoft.com/download>

---

## Running Locally

```bash
# 1. Clone the repository
git clone <your-repo-url>
cd UnitConversionApi

# 2. Restore dependencies
dotnet restore

# 3. Run the API
dotnet run --project UnitConversionApi

# The API will start at:
#   http://localhost:5000   (HTTP)
#   https://localhost:5001  (HTTPS)
#
# Swagger UI is available at the root:
#   http://localhost:5000
```

---

## Running Tests

```bash
dotnet test
```

---

## API Reference

### `POST /api/conversion`

Convert a value from one unit to another.

**Request body**

```json
{
  "value": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit"
}
```

**Success response (200)**

```json
{
  "inputValue": 100,
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "outputValue": 212,
  "category": "Temperature"
}
```

**Error response (400)**

```json
{
  "error": "Cannot convert between 'meter' (Length) and 'kilogram' (Weight). Units must belong to the same category."
}
```

---

### `GET /api/conversion/units`

Returns all supported units. Pass an optional `category` query parameter to filter.

```
GET /api/conversion/units?category=Temperature
```

---

### `GET /api/conversion/categories`

Returns the list of available measurement categories.

---

## Example `curl` Calls

```bash
# Meters to feet
curl -X POST http://localhost:5000/api/conversion \
     -H "Content-Type: application/json" \
     -d '{"value":1,"fromUnit":"meter","toUnit":"feet"}'

# 0°C to Kelvin
curl -X POST http://localhost:5000/api/conversion \
     -H "Content-Type: application/json" \
     -d '{"value":0,"fromUnit":"celsius","toUnit":"kelvin"}'

# List all temperature units
curl http://localhost:5000/api/conversion/units?category=Temperature
```

---

## Project Structure

```
UnitConversionApi/
├── Controllers/
│   └── ConversionController.cs   # HTTP endpoints
├── Models/
│   └── ConversionModels.cs       # Request / response DTOs
├── Services/
│   └── UnitConversionService.cs  # Business logic & interface
├── Converters/
│   └── UnitRegistry.cs           # All unit definitions live here
├── Program.cs                    # App bootstrap & DI registration
└── appsettings.json

UnitConversionApi.Tests/
└── UnitConversionServiceTests.cs # xUnit + FluentAssertions test suite
```

---

## Design Decisions & Trade-offs

### Data-driven unit registry
All units are declared as plain records in `UnitRegistry.cs`. Adding a new unit (e.g. furlong) requires one line — no new classes, no controller changes. This makes the system easy to scale to hundreds of units without structural changes.

### Linear vs. non-linear conversions
Linear units (length, weight, volume, speed) share a single conversion formula via `Factor`/`Offset`. Non-linear units (temperature) use optional `ToBase`/`FromBase` delegates. This keeps the registry uniform while handling edge cases correctly.

### Hardcoded data (by design)
The assessment specifies that conversion factors can be hardcoded for the current version. The registry pattern means migrating to a database in the future requires only replacing `UnitRegistry.All` with a repository call — the rest of the code stays the same.

### Swagger always enabled
Swagger UI is enabled in all environments (including production) to make the API self-documenting and easy to explore. In a production system you would likely restrict it to non-production environments or add authentication.

### Precision
Results are rounded to 10 decimal places internally. Callers that need fewer significant figures should round on their end. This avoids unnecessary data loss in chained conversions.
