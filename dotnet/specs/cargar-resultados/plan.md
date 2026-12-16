# Plan: Cargar resultados

**Módulo:** dotnet
**Spec:** `spec.md`

## Archivo de código
- `dotnet/src/Liga.Api/Program.cs` (el pedido y la regla de un solo archivo lo dejan ahí, junto a `GET /equipos`)

## Enfoque
El POST busca el partido por id, rechaza goles null o menores a 0, y reemplaza el record en la lista. El GET filtra por local o visitante y ordena por fecha e id. Equipo que no está en el arreglo: 404. Cada test levanta su propio `WebApplicationFactory` para no compartir la lista.

## Estándares que aplican
- Rutas en minúscula y plural. Records ya existentes. Goles sin jugar siguen `int?`.
- Endpoint de hasta 15 líneas. Sin NuGet nuevo. Tests xUnit con el id del criterio en el nombre.

## Riesgos y casos borde
- La lista es mutable y vive en el proceso: los tests no pueden compartir factory.
- Un gol ausente llega como null; si el DTO usa `int`, el 0 se confundiría con válido.
