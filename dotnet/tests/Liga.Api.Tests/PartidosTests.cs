using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosTests
{
    [Fact]
    public async Task CA1_post_devuelve_el_partido_actualizado()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.PostAsJsonAsync("/partidos", new { id = 2, golesLocal = 3, golesVisitante = 0 });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var partido = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.Equal(2, partido!.Id);
        Assert.Equal(3, partido.GolesLocal);
        Assert.Equal(0, partido.GolesVisitante);
        var guardados = await client.GetFromJsonAsync<Partido[]>("/equipos/mandiyu/partidos");
        Assert.Equal(3, guardados![0].GolesLocal);
        Assert.Equal(0, guardados[0].GolesVisitante);
    }

    [Fact]
    public async Task CA2_post_con_id_inexistente_responde_404()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.PostAsJsonAsync("/partidos", new { id = 99, golesLocal = 1, golesVisitante = 0 });

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA3_post_con_gol_negativo_responde_400_y_no_cambia()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.PostAsJsonAsync("/partidos", new { id = 4, golesLocal = -1, golesVisitante = 2 });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var guardados = await client.GetFromJsonAsync<Partido[]>("/equipos/curupay/partidos");
        Assert.Equal(4, guardados![0].Id);
        Assert.Equal(0, guardados[0].GolesLocal);
        Assert.Equal(2, guardados[0].GolesVisitante);
    }

    [Fact]
    public async Task CA4_get_devuelve_partidos_del_equipo_ordenados()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var partidos = await client.GetFromJsonAsync<Partido[]>("/equipos/camba-cua/partidos");

        Assert.NotNull(partidos);
        Assert.Equal([1, 6, 9], partidos.Select(p => p.Id));
        Assert.Null(partidos[2].GolesLocal);
        Assert.Null(partidos[2].GolesVisitante);
    }

    [Fact]
    public async Task CA5_post_sin_un_gol_responde_400_y_no_cambia()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var sinVisitante = await client.PostAsJsonAsync("/partidos", new { id = 5, golesLocal = 2 });
        var sinLocal = await client.PostAsJsonAsync("/partidos", new { id = 5, golesVisitante = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, sinVisitante.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, sinLocal.StatusCode);
        var guardados = await client.GetFromJsonAsync<Partido[]>("/equipos/river/partidos");
        Assert.Equal(5, guardados![1].Id);
        Assert.Equal(0, guardados[1].GolesLocal);
        Assert.Equal(1, guardados[1].GolesVisitante);
    }

    [Fact]
    public async Task CA6_get_de_equipo_inexistente_responde_404()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/equipos/inexistente/partidos");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task CA7_post_cero_a_cero_responde_200()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.PostAsJsonAsync("/partidos", new { id = 3, golesLocal = 0, golesVisitante = 0 });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var partido = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.Equal(0, partido!.GolesLocal);
        Assert.Equal(0, partido.GolesVisitante);
        var guardados = await client.GetFromJsonAsync<Partido[]>("/equipos/boca-unidos/partidos");
        Assert.Equal(3, guardados![0].Id);
        Assert.Equal(0, guardados[0].GolesLocal);
        Assert.Equal(0, guardados[0].GolesVisitante);
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task HU1_cargar_un_resultado_y_verlo_en_el_equipo()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var carga = await client.PostAsJsonAsync("/partidos", new { id = 9, golesLocal = 1, golesVisitante = 0 });

        Assert.Equal(HttpStatusCode.OK, carga.StatusCode);
        var partidos = await client.GetFromJsonAsync<Partido[]>("/equipos/camba-cua/partidos");
        Assert.NotNull(partidos);
        Assert.Equal(9, partidos[2].Id);
        Assert.Equal(1, partidos[2].GolesLocal);
        Assert.Equal(0, partidos[2].GolesVisitante);
    }
}
