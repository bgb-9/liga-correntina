import type { Equipo, Partido } from '../types'

type TarjetaPartidoProps = {
  partido: Partido
  equipos: Equipo[]
}

export function TarjetaPartido({ partido, equipos }: TarjetaPartidoProps) {
  const nombreLocal = equipos.find((equipo) => equipo.id === partido.local)?.nombre ?? partido.local
  const nombreVisitante = equipos.find((equipo) => equipo.id === partido.visitante)?.nombre ?? partido.visitante
  const hayResultado = partido.golesLocal !== null && partido.golesVisitante !== null
  const esEmpate = hayResultado && partido.golesLocal === partido.golesVisitante
  const ganaLocal = hayResultado && !esEmpate && partido.golesLocal! > partido.golesVisitante!
  const ganaVisitante = hayResultado && !esEmpate && partido.golesVisitante! > partido.golesLocal!

  return (
    <article aria-label={`Partido ${partido.id}`}>
      <p>Fecha {partido.fecha}</p>
      <div>
        <span aria-label={ganaLocal ? `Ganador: ${nombreLocal}` : undefined}>
          {nombreLocal}
        </span>
        {' - '}
        <span aria-label={ganaVisitante ? `Ganador: ${nombreVisitante}` : undefined}>
          {nombreVisitante}
        </span>
      </div>
      {!hayResultado && <p>Pendiente</p>}
      {hayResultado && (
        <>
          {esEmpate && <p>Empate</p>}
          <p>{partido.golesLocal} - {partido.golesVisitante}</p>
        </>
      )}
    </article>
  )
}
