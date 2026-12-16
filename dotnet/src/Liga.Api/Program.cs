var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Equipo[] equipos =
[
    new Equipo("camba-cua", "Camba Cuá FC"),
    new Equipo("mandiyu", "Deportivo Mandiyú"),
    new Equipo("boca-unidos", "Boca Unidos"),
    new Equipo("alvear", "Alvear"),
    new Equipo("curupay", "Curupay"),
    new Equipo("sportivo", "Sportivo"),
    new Equipo("river", "River Plate"),
    new Equipo("boca", "Boca Juniors"),
];

// Partidos en memoria: se reinician al reiniciar la API.
List<Partido> partidos =
[
    new(1, 1, "camba-cua", "river", 2, 1),
    new(2, 1, "mandiyu", "boca", 1, 1),
    new(3, 1, "boca-unidos", "alvear", 3, 0),
    new(4, 1, "curupay", "sportivo", 0, 2),
    new(5, 2, "river", "mandiyu", 0, 1),
    new(6, 2, "boca", "camba-cua", 2, 2),
    new(7, 2, "alvear", "curupay", 1, 0),
    new(8, 2, "sportivo", "boca-unidos", 1, 1),
    new(9, 3, "camba-cua", "mandiyu", null, null),
    new(10, 3, "boca-unidos", "river", null, null),
    new(11, 3, "boca", "alvear", null, null),
    new(12, 3, "sportivo", "curupay", null, null),
];

app.MapGet("/equipos", () => equipos);

app.MapPost("/partidos", (PedidoResultado pedido) => GuardarResultado(partidos, pedido));

app.MapGet("/equipos/{id}/partidos", (string id) => ObtenerPartidos(equipos, partidos, id));

app.Run();

static IResult GuardarResultado(List<Partido> partidos, PedidoResultado pedido)
{
    if (!SonGolesValidos(pedido))
        return Results.BadRequest();

    var indice = partidos.FindIndex(partido => partido.Id == pedido.Id);
    if (indice < 0)
        return Results.NotFound();

    var actualizado = partidos[indice] with
    {
        GolesLocal = pedido.GolesLocal,
        GolesVisitante = pedido.GolesVisitante,
    };
    partidos[indice] = actualizado;
    return Results.Ok(actualizado);
}

static bool SonGolesValidos(PedidoResultado pedido) =>
    pedido.GolesLocal is >= 0 && pedido.GolesVisitante is >= 0;

static bool HayEquipo(Equipo[] equipos, string id) =>
    equipos.Any(equipo => equipo.Id == id);

static IResult ObtenerPartidos(Equipo[] equipos, List<Partido> partidos, string id)
{
    if (!HayEquipo(equipos, id))
        return Results.NotFound();

    var delEquipo = partidos
        .Where(partido => partido.Local == id || partido.Visitante == id)
        .OrderBy(partido => partido.Fecha)
        .ThenBy(partido => partido.Id)
        .ToArray();

    return Results.Ok(delEquipo);
}

public record Equipo(string Id, string Nombre);

public record Partido(int Id, int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);

public record PedidoResultado(int Id, int? GolesLocal, int? GolesVisitante);

public partial class Program;
