# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080).

`POST /partidos` con `{ "id", "golesLocal", "golesVisitante" }` guarda el marcador de un partido que ya existe (200). Id desconocido: 404. Gol ausente o negativo: 400. El 0-0 es válido. `GET /equipos/{id}/partidos` devuelve los partidos de ese equipo, local o visitante, ordenados por fecha e id. Equipo desconocido: 404.

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5080/partidos -ContentType application/json -Body '{"id":9,"golesLocal":1,"golesVisitante":0}'
Invoke-RestMethod http://localhost:5080/equipos/camba-cua/partidos
```
