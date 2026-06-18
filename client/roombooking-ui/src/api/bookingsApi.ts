import api from './client'
import type { Booking, CreateBookingRequest, MeetingRoom, UpdateBookingRequest } from '../types'

// GET /api/rooms
export async function fetchRooms(): Promise<MeetingRoom[]> {
  const response = await api.get<MeetingRoom[]>('/rooms')
  return response.data
}

// GET /api/bookings with optional query filters
export async function fetchBookings(params?: {
  roomId?: string
  from?: string
  to?: string
}): Promise<Booking[]> {
  const response = await api.get<Booking[]>('/bookings', { params })
  return response.data
}

// POST /api/bookings
export async function createBooking(request: CreateBookingRequest): Promise<Booking> {
  const response = await api.post<Booking>('/bookings', request)
  return response.data
}

// PUT /api/bookings/{id}
export async function updateBooking(id: string, request: UpdateBookingRequest): Promise<Booking> {
  const response = await api.put<Booking>(`/bookings/${id}`, request)
  return response.data
}

// DELETE /api/bookings/{id} — cancels (soft-deletes) the booking
export async function cancelBooking(id: string): Promise<void> {
  await api.delete(`/bookings/${id}`)
}

// POST /api/bookings/{id}/expire — hard-deletes the booking after its end time
export async function expireBooking(id: string): Promise<void> {
  await api.post(`/bookings/${id}/expire`)
}
