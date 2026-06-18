import { defineStore } from 'pinia'
import { ref } from 'vue'
import * as bookingsApi from '../api/bookingsApi'
import { getErrorMessage } from '../api/client'
import type { Booking, MeetingRoom } from '../types'

// Pinia store — central state for the entire booking UI
export const useBookingStore = defineStore('bookings', () => {
  const rooms = ref<MeetingRoom[]>([])           // Seeded rooms from API
  const bookings = ref<Booking[]>([])             // Active bookings from API
  const loading = ref(false)                     // True while an API call is in progress
  const error = ref<string | null>(null)         // Error message for toast display
  const successMessage = ref<string | null>(null) // Success toast title
  const successDetail = ref<string | null>(null)  // Success toast detail (room + location)
  const selectedRoomId = ref<string>('')           // Room filter dropdown value

  function clearMessages() {
    error.value = null
    successMessage.value = null
    successDetail.value = null
  }

  function setSuccess(title: string, detail?: string) {
    successMessage.value = title
    successDetail.value = detail ?? null
  }

  function getRoom(roomId: string) {
    return rooms.value.find((room) => room.id === roomId)
  }

  async function loadRooms() {
    rooms.value = await bookingsApi.fetchRooms()
  }

  async function loadBookings(options?: { preserveMessages?: boolean }) {
    loading.value = true
    if (!options?.preserveMessages) {
      clearMessages()  // Clear toasts when user changes filter
    }

    try {
      bookings.value = await bookingsApi.fetchBookings({
        roomId: selectedRoomId.value || undefined,
      })
    } catch (err) {
      error.value = getErrorMessage(err)
    } finally {
      loading.value = false
    }
  }

  // Reload list after create/update/cancel WITHOUT clearing the success toast
  async function refreshBookings() {
    try {
      bookings.value = await bookingsApi.fetchBookings({
        roomId: selectedRoomId.value || undefined,
      })
    } catch (err) {
      error.value = getErrorMessage(err)
    }
  }

  async function initialize() {
    loading.value = true
    clearMessages()

    try {
      await Promise.all([loadRooms(), loadBookings()])
    } catch (err) {
      error.value = getErrorMessage(err)
    } finally {
      loading.value = false
    }
  }

  async function createBooking(payload: {
    roomId: string
    title: string
    startTime: string
    endTime: string
  }) {
    loading.value = true
    clearMessages()

    try {
      const booking = await bookingsApi.createBooking(payload)
      const room = getRoom(payload.roomId)
      setSuccess(
        `Booking created successfully!`,
        room
          ? `"${payload.title}" at ${room.name} · ${room.location}`
          : `"${payload.title}" has been scheduled.`,
      )
      await refreshBookings()
      return booking
    } catch (err) {
      error.value = getErrorMessage(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function updateBooking(
    id: string,
    payload: {
      roomId: string
      title: string
      startTime: string
      endTime: string
    },
  ) {
    loading.value = true
    clearMessages()

    try {
      await bookingsApi.updateBooking(id, payload)
      const room = getRoom(payload.roomId)
      setSuccess(
        'Booking updated successfully!',
        room ? `${room.name} · ${room.location}` : undefined,
      )
      await refreshBookings()
    } catch (err) {
      error.value = getErrorMessage(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function cancelBooking(id: string) {
    loading.value = true
    clearMessages()

    try {
      await bookingsApi.cancelBooking(id)
      setSuccess('Booking cancelled successfully.', 'The time slot is now available for others.')
      await refreshBookings()
    } catch (err) {
      error.value = getErrorMessage(err)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function expireBooking(id: string, title?: string) {
    try {
      await bookingsApi.expireBooking(id)
      bookings.value = bookings.value.filter((booking) => booking.id !== id)
      setSuccess(
        'Booking ended.',
        title ? `"${title}" was removed because its time slot has expired.` : undefined,
      )
    } catch (err) {
      // Another client or the background worker may have removed it already.
      await refreshBookings()
    }
  }

  return {
    rooms,
    bookings,
    loading,
    error,
    successMessage,
    successDetail,
    selectedRoomId,
    initialize,
    loadBookings,
    createBooking,
    updateBooking,
    cancelBooking,
    expireBooking,
    clearMessages,
  }
})
