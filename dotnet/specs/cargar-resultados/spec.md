# Cargar resultados

**Módulo:** dotnet
**Estado:** implementada

## Problema
Hay partidos en memoria, algunos sin goles. Falta cargarle el resultado a uno y ver los partidos de un equipo.

## Decisiones
- `POST /partidos` actualiza un partido existente. Body: `{ "id", "golesLocal", "golesVisitante" }`. No crea partidos.
- Id inexistente: 404. Goles ausentes o negativos: 400 y el partido no cambia. Un resultado ya cargado se puede pisar.
- OK: 200 con el partido (`id`, `fecha`, `local`, `visitante`, `golesLocal`, `golesVisitante`).
- `GET /equipos/{id}/partidos`: local o visitante, también sin jugar, orden fecha y después id. Equipo inexistente: 404.
- Supuesto: el id del equipo es el slug exacto (`camba-cua`). Sin tope de goles. El 0 es un gol válido.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | hincha | cargar el resultado de un partido y verlo en el equipo | dejar el marcador consultable |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | el partido 2 está 1-1 | `POST /partidos` con id 2, golesLocal 3 y golesVisitante 0 | 200 con el partido actualizado (id 2, golesLocal 3, golesVisitante 0) y queda 3-0 |
| CA-2 | HU-1 | no existe el partido 99 | `POST /partidos` con id 99 y goles 1-0 | 404 |
| CA-3 | HU-1 | el partido 4 está 0-2 | `POST /partidos` con id 4 y golesLocal -1 | 400 y sigue 0-2 |
| CA-4 | HU-1 | la fecha 3 de camba-cua no se jugó | `GET /equipos/camba-cua/partidos` | 1, 6 y 9, en ese orden; el 9 sin goles |
| CA-5 | HU-1 | el partido 5 está 0-1 | `POST /partidos` con id 5 sin golesVisitante, o sin golesLocal | 400 y sigue 0-1 |
| CA-6 | HU-1 | no existe el equipo `inexistente` | `GET /equipos/inexistente/partidos` | 404 |
| CA-7 | HU-1 | el partido 3 está 3-0 | `POST /partidos` con id 3, golesLocal 0 y golesVisitante 0 | 200 y el partido queda 0-0 |

## Fuera de alcance
- Crear partidos, borrar, tabla de posiciones, persistencia.
