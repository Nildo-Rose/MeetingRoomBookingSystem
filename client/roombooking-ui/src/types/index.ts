// TypeScript interfaces matching the API JSON response/request shapes (camelCase)

export interface MeetingRoom {
  id: string
  name: string
  capacity: number
  location: string      // Text description shown in UI and map popup
  latitude: number      // For Leaflet map pin
  longitude: number     // For Leaflet map pin
}

export interface Booking {
  id: string
  roomId: string
  roomName: string
  roomLocation: string
  roomLatitude: number
  roomLongitude: number
  title: string
  startTime: string     // ISO-like string from API
  endTime: string
  isCancelled: boolean
}

export interface CreateBookingRequest {
  roomId: string
  title: string
  startTime: string
  endTime: string
}

export interface UpdateBookingRequest {
  roomId: string
  title: string
  startTime: string
  endTime: string
}

// Shape of error JSON returned by ExceptionHandlingMiddleware
export interface ValidationErrorResponse {
  title: string
  status: number
  errors?: Record<string, string[]>
}
