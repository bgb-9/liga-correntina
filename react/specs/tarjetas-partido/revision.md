# Revision de la tarea

Resultado: no aprobada. La revision fue realizada por el agente revisor contra `spec.md`, `plan.md`, `tasks.md`, `docs/estandares/general.md` y `docs/estandares/react.md`.

1. **Bloqueante - CA-2 / HU-1:** no hay estilo que distinga visualmente al ganador. La implementacion solo agrega `aria-label="Ganador: ..."` a un span y [estilos.css](/C:/Users/bygom/OneDrive/Desktop/cloud/liga-correntina/react/src/estilos.css) no contiene reglas para ese estado. Por lo tanto, no se cumple la decision de la spec de resaltar visualmente el nombre del ganador.
2. **CA-1:** el test genera 12 partidos sinteticos y verifica tarjetas, nombres y fecha, pero no verifica los marcadores jugados ni que sean los 12 partidos reales del JSON. La implementacion parece renderizar los 12 partidos integrados en App, pero la cobertura no demuestra todos los datos exigidos por el criterio.
3. **CA-2:** el test solo verifica el `aria-label` del ganador local. No prueba visualmente el destacado ni el ganador visitante. El uso de accesibilidad no sustituye el requisito visual.
4. **CA-3:** la implementacion y el test cubren empate y ausencia de destacados. No se observa evidencia de casos borde adicionales dentro del alcance.
5. **CA-4:** la implementacion y el test cubren goles null y Pendiente. Seria mas robusto probar el caso donde solo uno de los dos goles es null, aunque el criterio especifica goles null y la integridad de datos no indica si puede ocurrir parcialmente.
6. **E2E:** existe una prueba HU-1 en [inicio.spec.ts](/C:/Users/bygom/OneDrive/Desktop/cloud/liga-correntina/react/e2e/inicio.spec.ts), pero `T4` sigue sin marcar en `tasks.md`. La prueba cubre tarjetas, ganador, empate y pendiente; el resultado debe quedar trazado en tareas. El estandar indica un E2E por tarea del caso principal; hay otra prueba previa en el mismo archivo, que corresponde al alcance existente y no puede identificarse como parte de esta tarea.
7. **T3:** aparece marcada, pero no hay evidencia verificable de que la prueba humana se realizara antes de crear el E2E. Solo la persona puede marcarla.
8. **T5:** sigue pendiente y es consistente con que el README y el estado de implementacion no fueron actualizados.
9. **Estandares:** [TarjetaPartido.tsx](/C:/Users/bygom/OneDrive/Desktop/cloud/liga-correntina/react/src/components/TarjetaPartido.tsx) parece superar las 20 lineas por funcion si se cuentan cuerpo y JSX contra el limite general. El componente cumple el limite propio de 60 lineas de JSX/logica por muy poco margen. No se observa uso de `any`, el componente es funcional, usa props tipadas y key estable.
10. **Codigo orientado a pruebas:** no se identifica logica de negocio exclusivamente test-only. El `aria-label` de ganador mejora la accesibilidad, pero no reemplaza el destacado visual exigido.
11. **Fuera de alcance:** no se detectaron cambios ajenos a la tarea en los archivos revisados. El modulo react es el unico considerado.

## Conclusion

No aprobar hasta que el ganador tenga una diferencia visual verificable (por ejemplo, estilo aplicado al nombre) y se complete la cobertura de CA-1/CA-2, incluido el ganador visitante y los marcadores de partidos jugados. T4 debe marcarse solo cuando se haya completado y ejecutado su prueba, y T5 requiere el cierre/documentacion.
