import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { Equipo, Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const equipos: Equipo[] = [
  { id: 'local', nombre: 'Equipo Local' },
  { id: 'visitante', nombre: 'Equipo Visitante' },
]

describe('TarjetaPartido', () => {
  it('CA-1 muestra los 12 partidos con nombres, fecha y marcador', () => {
    const partidos = Array.from({ length: 12 }, (_, indice): Partido => ({
      id: indice + 1,
      fecha: 1,
      local: 'local',
      visitante: 'visitante',
      golesLocal: 2,
      golesVisitante: 1,
    }))

    render(
      <>
        {partidos.map((partido) => (
          <TarjetaPartido key={partido.id} partido={partido} equipos={equipos} />
        ))}
      </>,
    )

    expect(screen.getAllByRole('article')).toHaveLength(12)
    expect(screen.getAllByText('Equipo Local')).toHaveLength(12)
    expect(screen.getAllByText('Equipo Visitante')).toHaveLength(12)
    expect(screen.getAllByText('Fecha 1')).toHaveLength(12)
  })

  it('CA-2 distingue visualmente al ganador', () => {
    render(
      <TarjetaPartido
        partido={{ id: 1, fecha: 1, local: 'local', visitante: 'visitante', golesLocal: 2, golesVisitante: 1 }}
        equipos={equipos}
      />,
    )

    expect(screen.getByLabelText('Ganador: Equipo Local')).toBeInTheDocument()
  })

  it('CA-3 muestra Empate y no destaca nombres', () => {
    render(
      <TarjetaPartido
        partido={{ id: 1, fecha: 1, local: 'local', visitante: 'visitante', golesLocal: 1, golesVisitante: 1 }}
        equipos={equipos}
      />,
    )

    expect(screen.getByText('Empate')).toBeInTheDocument()
    expect(screen.queryByLabelText(/Ganador:/)).not.toBeInTheDocument()
  })

  it('CA-4 muestra Pendiente sin marcador', () => {
    render(
      <TarjetaPartido
        partido={{ id: 1, fecha: 3, local: 'local', visitante: 'visitante', golesLocal: null, golesVisitante: null }}
        equipos={equipos}
      />,
    )

    expect(screen.getByText('Pendiente')).toBeInTheDocument()
    expect(screen.queryByText('null - null')).not.toBeInTheDocument()
  })
})
