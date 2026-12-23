using System.Text.Json;

namespace Mora.API.Endpoints;

public static class ResolvePincodeEndpoint
{
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(4) };

    public static RouteGroupBuilder MapResolvePincodeEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/pincode/{pin}", async (string pin, CancellationToken ct) =>
        {
            var clean = pin.Trim();
            if (clean.Length != 6 || !clean.All(char.IsDigit))
            {
                return Results.BadRequest(new { message = "Please enter a valid 6-digit PIN code." });
            }

            // Primary: India Post PIN API
            try
            {
                var json = await SharedHttp.GetStringAsync($"https://api.postalpincode.in/pincode/{clean}", ct);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement[0];
                if (root.TryGetProperty("Status", out var status) &&
                    status.GetString() == "Success" &&
                    root.TryGetProperty("PostOffice", out var offices) &&
                    offices.GetArrayLength() > 0)
                {
                    var first = offices[0];
                    var district = first.TryGetProperty("District", out var d) ? d.GetString() : null;
                    var block = first.TryGetProperty("Block", out var b) ? b.GetString() : null;
                    var name = first.TryGetProperty("Name", out var n) ? n.GetString() : null;
                    var state = first.TryGetProperty("State", out var s) ? s.GetString() : null;
                    var city = !string.IsNullOrWhiteSpace(district) ? district : (block ?? name ?? "India");
                    return Results.Ok(new { pin = clean, city, area = name, state });
                }
            }
            catch
            {
                // Try secondary live postal lookup
            }

            // Secondary: Zippopotam India PIN API
            try
            {
                var json = await SharedHttp.GetStringAsync($"https://api.zippopotam.us/in/{clean}", ct);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("places", out var places) && places.GetArrayLength() > 0)
                {
                    var first = places[0];
                    var placeName = first.TryGetProperty("place name", out var p) ? p.GetString() : null;
                    var state = first.TryGetProperty("state", out var s) ? s.GetString() : null;
                    var city = !string.IsNullOrWhiteSpace(placeName) ? placeName : (state ?? "India");
                    return Results.Ok(new { pin = clean, city, area = placeName, state });
                }
            }
            catch
            {
                // Both external lookups unavailable
            }

            return Results.Ok(new { pin = clean, city = "India", area = (string?)null, state = "India" });
        })
        .WithSummary("Resolve Indian city and state from 6-digit PIN code")
        .AllowAnonymous();

        return group;
    }
}
