## Comentarios (dotnet, hecho con Cursor)

- Usé Cursor en lugar de Claude Code. El comando y los agentes funcionaron con una adaptación mínima.

- La primera spec no cubría el gol faltante ni el 404 del GET. Lo pedí antes de aprobar y quedaron como CA-5 y CA-6.

- Probé a mano los casos de error, no solo el caso feliz (404, 400 por gol negativo, 400 por gol faltante, 0-0).

- El revisor detectó un choque: la spec pedía todo el código en Program.cs y [dotnet.md](http://dotnet.md) pide separar Modelos y Endpoints. Conviene que la spec y los estándares se revisen juntos antes de aprobar.

- Huecos que quedaron: test de golesVisitante negativo solo, test de desempate por id con la misma fecha, y CA-5 con dos POST en un test.

- Desvíos de estándares señalados: GuardarResultado supera el límite de líneas y SonGolesValidos no usa prefijo es/tiene/hay.
