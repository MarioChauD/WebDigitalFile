using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

// Uso:
//   DescargaDocMaterial.exe                          -> usa fechas de appsettings.json
//   DescargaDocMaterial.exe 2026-10-01 2026-10-31    -> desde / hasta
// Credenciales: appsettings.json (Usuario/Password) o variables de entorno SAP_USER / SAP_PASS.

var cfg = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var s = cfg.GetSection("Sap");
string host      = s["Host"]!.TrimEnd('/');
string servicio  = s["Servicio"]!.Trim('/');
string entidad   = s["Entidad"]!;
string client    = s["Client"] ?? "";
string filtro    = s["Filtro"] ?? "";
string desde     = args.Length > 0 ? args[0] : s["FechaDesde"]!;
string hasta     = args.Length > 1 ? args[1] : s["FechaHasta"]!;
string usuario   = Environment.GetEnvironmentVariable("SAP_USER") ?? s["Usuario"] ?? "";
string password  = Environment.GetEnvironmentVariable("SAP_PASS") ?? s["Password"] ?? "";
bool ignorarSsl  = bool.TryParse(s["IgnorarErroresSsl"], out var b) && b;
string carpeta   = Path.GetFullPath(s["CarpetaSalida"] ?? "salida");

if (string.IsNullOrWhiteSpace(usuario))
{
    Console.Write("Usuario SAP: ");
    usuario = Console.ReadLine() ?? "";
}
if (string.IsNullOrWhiteSpace(password))
{
    Console.Write("Password: ");
    password = LeerPassword();
}

var handler = new HttpClientHandler();
if (ignorarSsl)
    handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

using var http = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(10) };
http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
    "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{usuario}:{password}")));

// Las fechas son parametros de la entidad (key), no van entre comillas.
var url = $"{host}/{servicio}/{entidad}(P_FECHA_DESDE={desde},P_FECHA_HASTA={hasta})/Set";
var query = new List<string>();
if (!string.IsNullOrWhiteSpace(filtro)) query.Add("$filter=" + Uri.EscapeDataString(filtro));
if (!string.IsNullOrWhiteSpace(client)) query.Add("sap-client=" + client);
if (query.Count > 0) url += "?" + string.Join("&", query);

Console.WriteLine($"Descargando {desde} -> {hasta}");
var registros = new List<JsonElement>();
string? siguiente = url;
int pagina = 0;

try
{
    while (siguiente != null)
    {
        pagina++;
        using var resp = await http.GetAsync(siguiente);
        string cuerpo = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
        {
            Console.Error.WriteLine($"Error HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}\n{cuerpo}");
            return 1;
        }

        using var doc = JsonDocument.Parse(cuerpo);
        foreach (var item in doc.RootElement.GetProperty("value").EnumerateArray())
            registros.Add(item.Clone());

        // Paginacion del servidor (OData v4)
        siguiente = null;
        if (doc.RootElement.TryGetProperty("@odata.nextLink", out var nl))
        {
            var link = nl.GetString()!;
            siguiente = Uri.IsWellFormedUriString(link, UriKind.Absolute)
                ? link
                : new Uri(new Uri(siguiente ?? url), link).ToString();
        }
        Console.WriteLine($"  pagina {pagina}: acumulado {registros.Count} registros");
    }
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine("No se pudo conectar: " + ex.Message +
        "\nSi es error de certificado, pon IgnorarErroresSsl=true en appsettings.json.");
    return 1;
}

Directory.CreateDirectory(carpeta);
string baseNombre = $"{entidad}_{desde}_{hasta}";
string rutaJson = Path.Combine(carpeta, baseNombre + ".json");
string rutaCsv  = Path.Combine(carpeta, baseNombre + ".csv");

File.WriteAllText(rutaJson,
    JsonSerializer.Serialize(registros, new JsonSerializerOptions { WriteIndented = true }),
    new UTF8Encoding(false));
EscribirCsv(rutaCsv, registros);

Console.WriteLine($"Listo: {registros.Count} registros.\n  {rutaJson}\n  {rutaCsv}");
return 0;

static void EscribirCsv(string ruta, List<JsonElement> filas)
{
    var columnas = new List<string>();
    foreach (var f in filas)
        foreach (var p in f.EnumerateObject())
            if (!columnas.Contains(p.Name)) columnas.Add(p.Name);

    using var w = new StreamWriter(ruta, false, new UTF8Encoding(true)); // BOM para Excel
    w.WriteLine(string.Join(";", columnas.Select(Esc)));
    foreach (var f in filas)
    {
        var celdas = columnas.Select(c =>
        {
            if (!f.TryGetProperty(c, out var v)) return "";
            return v.ValueKind switch
            {
                JsonValueKind.String => v.GetString() ?? "",
                JsonValueKind.Null   => "",
                _                    => v.GetRawText()
            };
        });
        w.WriteLine(string.Join(";", celdas.Select(Esc)));
    }
}

static string Esc(string t) =>
    t.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0 ? "\"" + t.Replace("\"", "\"\"") + "\"" : t;

static string LeerPassword()
{
    var sb = new StringBuilder();
    ConsoleKeyInfo k;
    while ((k = Console.ReadKey(true)).Key != ConsoleKey.Enter)
    {
        if (k.Key == ConsoleKey.Backspace) { if (sb.Length > 0) sb.Length--; }
        else sb.Append(k.KeyChar);
    }
    Console.WriteLine();
    return sb.ToString();
}
