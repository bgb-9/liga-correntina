## Comentarios (dotnet, hecho con Cursor)

- Usé Cursor en lugar de Claude Code. El comando y los agentes funcionaron con una adaptación mínima.

- La primera spec no cubría el gol faltante ni el 404 del GET. Lo pedí antes de aprobar y quedaron como CA-5 y CA-6.

- Probé a mano los casos de error, no solo el caso feliz (404, 400 por gol negativo, 400 por gol faltante, 0-0).

- El revisor detectó un choque: la spec pedía todo el código en Program.cs y [dotnet.md](http://dotnet.md) pide separar Modelos y Endpoints. Conviene que la spec y los estándares se revisen juntos antes de aprobar.

- Huecos que quedaron: test de golesVisitante negativo solo, test de desempate por id con la misma fecha, y CA-5 con dos POST en un test.

- Desvíos de estándares señalados: GuardarResultado supera el límite de líneas y SonGolesValidos no usa prefijo es/tiene/hay.

## Comentarios (react, hecho con Copilot)

- Usé Copilot SDK en VS Code y el agente revisor sobre la tarea de tarjetas de partidos, contra la spec y los estándares general y de react.

- El revisor identificó que el nombre del ganador tenía un `aria-label`, pero no había un estilo visual que lo distinguiera, por lo que CA-2 y HU-1 quedaron pendientes de aprobación.

- También señaló cobertura incompleta en CA-1 y CA-2: faltan validar los marcadores jugados contra los datos reales y probar el ganador visitante.

- La revisión se guardó en `react/specs/tarjetas-partido/revision.md`; no se modificaron código ni tests durante la revisión.
