// Fixed coordinates for the DVT Sandton office — centre of the Leaflet map
export const OFFICE_CENTER = {
  latitude: -26.10758,
  longitude: 28.05672,
  label: 'DVT Sandton Office · 23 Rivonia Road',
} as const

// Minimal room shape required by the RoomMap component
export interface MapRoom {
  id: string
  name: string
  location: string
  latitude: number
  longitude: number
}
