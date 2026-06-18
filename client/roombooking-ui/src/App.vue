<script setup lang="ts">
// Root page component — wires together store, form, list, map, and toasts
import { onMounted, ref } from 'vue'
import ToastNotification from './components/ToastNotification.vue'
import BookingForm from './components/BookingForm.vue'
import BookingList from './components/BookingList.vue'
import { useBookingStore } from './stores/bookingStore'
import type { Booking } from './types'
import type { BookingFormValues } from './validation/bookingSchema'
import { toApiDateTime } from './utils/datetime'
import { OFFICE_CENTER } from './constants/office'
import RoomMap from './components/RoomMap.vue'

const store = useBookingStore()                    // Pinia store for all API state
const editingBooking = ref<Booking | null>(null)   // Non-null when user clicked Edit

const officeLocation = OFFICE_CENTER.label         // Shown in page header badge

onMounted(() => {
  store.initialize()  // Load rooms and bookings when page opens
})

async function handleFilterChange() {
  await store.loadBookings()  // Re-fetch when room filter dropdown changes
}

async function handleSubmit(values: BookingFormValues) {
  const payload = {
    roomId: values.roomId,
    title: values.title,
    startTime: toApiDateTime(values.startTime),  // Convert datetime-local to API format
    endTime: toApiDateTime(values.endTime),
  }

  try {
    if (editingBooking.value) {
      await store.updateBooking(editingBooking.value.id, payload)
      editingBooking.value = null  // Exit edit mode after save
    } else {
      await store.createBooking(payload)
    }
  } catch {
    // Store already captures API validation errors for the error toast.
  }
}

function handleEdit(booking: Booking) {
  editingBooking.value = booking       // Populate form via BookingForm watcher
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

async function handleCancel(booking: Booking) {
  const confirmed = window.confirm(`Cancel booking "${booking.title}"?`)
  if (!confirmed) {
    return
  }

  await store.cancelBooking(booking.id)

  if (editingBooking.value?.id === booking.id) {
    editingBooking.value = null  // Clear form if cancelling the booking being edited
  }
}

async function handleExpire(booking: Booking) {
  await store.expireBooking(booking.id, booking.title)

  if (editingBooking.value?.id === booking.id) {
    editingBooking.value = null
  }
}

function handleCancelEdit() {
  editingBooking.value = null  // Return form to create mode
}
</script>

<template>
  <div class="app-shell">
    <header class="hero">
      <div>
        <p class="eyebrow">DVT Meeting Room Booking</p>
        <h1>Office Meeting Scheduler</h1>
        <p class="subtitle">
          View, create, edit, and cancel room bookings with conflict prevention built in.
        </p>
        <p class="office-location">
          <span aria-hidden="true">🏢</span> {{ officeLocation }}
        </p>
      </div>
    </header>

    <ToastNotification
      v-if="store.successMessage"
      :title="store.successMessage!"
      :detail="store.successDetail ?? undefined"
      type="success"
      @dismiss="store.clearMessages()"
    />
    <ToastNotification
      v-if="store.error"
      :title="store.error!"
      type="error"
      @dismiss="store.clearMessages()"
    />

    <section class="filters panel">
      <label>
        Filter by room
        <select v-model="store.selectedRoomId" @change="handleFilterChange">
          <option value="">All rooms</option>
          <option v-for="room in store.rooms" :key="room.id" :value="room.id">
            {{ room.name }} — {{ room.location }}
          </option>
        </select>
      </label>
    </section>

    <section v-if="store.rooms.length" class="map-panel panel">
      <div class="map-panel-header">
        <h2>Office Map</h2>
        <p>Meeting rooms at our Sandton campus — click a pin for details.</p>
      </div>
      <RoomMap
        :rooms="store.rooms"
        :highlighted-room-id="store.selectedRoomId || editingBooking?.roomId || null"
        height="280px"
      />
    </section>

    <main class="layout">
      <BookingForm
        :rooms="store.rooms"
        :booking="editingBooking"
        :loading="store.loading"
        @submit="handleSubmit"
        @cancel-edit="handleCancelEdit"
      />
      <BookingList
        :bookings="store.bookings"
        :loading="store.loading"
        @edit="handleEdit"
        @cancel="handleCancel"
        @expire="handleExpire"
      />
    </main>
  </div>
</template>

<style scoped>
.app-shell {
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem 1rem 3rem;
}

.hero {
  margin-bottom: 1.5rem;
}

.eyebrow {
  text-transform: uppercase;
  letter-spacing: 0.08em;
  font-size: 0.8rem;
  color: #2563eb;
  margin: 0 0 0.5rem;
  font-weight: 700;
}

.hero h1 {
  margin: 0;
  font-size: 2.2rem;
}

.subtitle {
  margin: 0.5rem 0 0;
  color: #4b5563;
}

.office-location {
  display: inline-flex;
  align-items: center;
  gap: 0.4rem;
  margin: 0.85rem 0 0;
  padding: 0.45rem 0.8rem;
  border-radius: 999px;
  background: linear-gradient(135deg, #eff6ff 0%, #ede9fe 100%);
  color: #4338ca;
  font-size: 0.9rem;
  font-weight: 600;
}

.panel {
  background: #fff;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  padding: 1rem 1.25rem;
  margin-bottom: 1rem;
}

.filters label {
  display: grid;
  gap: 0.35rem;
  font-weight: 600;
}

.filters select {
  max-width: 100%;
  border: 1px solid #d1d5db;
  border-radius: 8px;
  padding: 0.65rem 0.75rem;
  font: inherit;
}

.map-panel-header h2 {
  margin: 0 0 0.25rem;
  font-size: 1.1rem;
}

.map-panel-header p {
  margin: 0 0 0.85rem;
  color: #6b7280;
  font-size: 0.92rem;
}

.layout {
  display: grid;
  gap: 1.5rem;
}

@media (min-width: 960px) {
  .layout {
    grid-template-columns: 1fr 1.1fr;
    align-items: start;
  }
}
</style>
