# Tarjetas de partidos

**Modulo:** react
**Estado:** aprobada

## Problema
Quiero ver cada partido en una tarjeta y distinguir facilmente al ganador.

## Decisiones
Salieron del grill-me:

- Se muestran los 12 partidos, en el orden del JSON.
- Los partidos pendientes (goles null) muestran "Pendiente" y no marcador.
- El nombre del ganador se resalta visualmente.
- Los empates muestran "Empate" y ningun nombre resaltado.
- Los ids se resuelven a nombres mediante equipos.json.
- No hay filtros ni agrupacion por fecha.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | aficionado | ver partidos en tarjetas | identificar resultados, pendientes y ganadores |

## Criterios de aceptacion

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | existen 12 partidos | se muestra la pantalla | se renderizan 12 tarjetas con nombres, fecha y marcador jugado |
| CA-2 | HU-1 | un partido tiene ganador | se renderiza la tarjeta | el nombre del ganador se distingue visualmente |
| CA-3 | HU-1 | un partido esta empatado | se renderiza la tarjeta | muestra "Empate" y ningun nombre resaltado |
| CA-4 | HU-1 | un partido tiene goles null | se renderiza la tarjeta | muestra "Pendiente" sin marcador |

## Fuera de alcance
- Filtros, agrupacion por fecha y navegacion.
- Edicion de partidos o persistencia.
