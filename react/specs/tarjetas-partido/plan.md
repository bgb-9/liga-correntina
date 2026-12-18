# Plan: Tarjetas de partidos

**Modulo:** react
**Spec:** `spec.md`

## Archivo de codigo
Ruta del componente nuevo y su integracion necesaria:

- `src/components/TarjetaPartido.tsx`
- `src/App.tsx` (integracion)

## Enfoque
Crear el componente de tarjeta con props tipadas, resolver nombres por id y calcular ganador/empate/pendiente para presentar el estado. Integrarlo en App junto a los datos JSON y probar el resultado con Testing Library.

## Estandares que aplican
- Componentes funcionales, props <=5 y nombres PascalCase/camelCase.
- Sin any; import type; key estable.
- Tests por CA en el test del componente y busqueda por rol/label.

## Riesgos y casos borde
- Goles null representan pendientes.
- Marcador empatado no debe resaltar ningun equipo.
