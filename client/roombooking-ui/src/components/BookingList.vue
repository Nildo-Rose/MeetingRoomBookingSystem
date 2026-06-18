<script setup lang="ts">
// Displays the list of active bookings with countdown, Edit and Cancel actions
import { computed } from 'vue'
import { useBookingExpiry } from '../composables/useBookingExpiry'
import type { Booking } from '../types'
import { formatBookingDateTime, parseBookingDateTime } from '../utils/datetime'
import {
  formatCountdown,
  getCountdownUrgency,
  getRemainingMs,
} from '../utils/countdown'

const props = defineProps<{
  bookings: Booking[]  // From Pinia store
  loading: boolean      // Shows loading message while fetching
}>()

const emit = defineEmits<{
  edit: [booking: Booking]     // Parent opens form in edit mode
  cancel: [booking: Booking]  // Parent calls store.cancelBooking
  expire: [booking: Booking]  // Parent removes booking when countdown hits zero
}>()

const hasBookings = computed(() => props.bookings.length > 0)

const { now } = useBookingExpiry(
  () => props.bookings,
  (booking) => emit('expire', booking),
)

function remainingFor(booking: Booking) {
  return getRemainingMs(booking.endTime, now.value)
}

function countdownLabel(booking: Booking) {
  const remaining = remainingFor(booking)
  if (remaining <= 0) {
    return 'Removing...'
  }
  return `Ends in ${formatCountdown(remaining)}`
}

function countdownClass(booking: Booking) {
  return `countdown countdown--${getCountdownUrgency(remainingFor(booking))}`
}

function isLive(booking: Booking) {
  const start = parseBookingDateTime(booking.startTime)
  const end = parseBookingDateTime(booking.endTime)
  const current = new Date(now.value)
  return current >= start && current < end
}
</script>

<template>
  <section class="panel">
    <div class="panel-header">
      <h2>Current Bookings</h2>
      <p>View scheduled meetings across the office. Expired bookings are removed automatically.</p>
    </div>

    <div v-if="loading" class="state">Loading bookings...</div>
    <div v-else-if="!hasBookings" class="state empty">
      <span class="empty-icon" aria-hidden="true">📅</span>
      <p>No bookings found for the selected filters.</p>
    </div>

    <div v-else class="booking-list">
      <article
        v-for="booking in bookings"
        :key="booking.id"
        class="booking-card"
        :class="{ live: isLive(booking) }"
      >
        <div class="booking-content">
          <div class="booking-top">
            <h3>{{ booking.title }}</h3>
            <span :class="countdownClass(booking)" role="timer" :aria-live="isLive(booking) ? 'polite' : 'off'">
              <span class="countdown-icon" aria-hidden="true">⏱</span>
              {{ countdownLabel(booking) }}
            </span>
          </div>
          <p class="room">
            <span class="badge">{{ booking.roomName }}</span>
            <span v-if="isLive(booking)" class="live-badge">In progress</span>
          </p>
          <p v-if="booking.roomLocation" class="location">
            <span aria-hidden="true">📍</span> {{ booking.roomLocation }}
          </p>
          <p class="time">
            {{ formatBookingDateTime(booking.startTime) }} –
            {{ formatBookingDateTime(booking.endTime) }}
          </p>
        </div>
        <div class="actions">
          <button type="button" class="secondary" @click="emit('edit', booking)">Edit</button>
          <button type="button" class="danger" @click="emit('cancel', booking)">Cancel</button>
        </div>
      </article>
    </div>
  </section>
</template>

<style scoped>
.panel {
  background: #fff;
  border: 1px solid #e5e7eb;
  border-radius: 16px;
  padding: 1.5rem;
  box-shadow: 0 8px 24px rgba(15, 23, 42, 0.04);
}

.panel-header h2 {
  margin: 0 0 0.25rem;
}

.panel-header p {
  margin: 0 0 1rem;
  color: #6b7280;
}

.state {
  color: #6b7280;
  padding: 1rem 0;
}

.state.empty {
  text-align: center;
  padding: 2rem 1rem;
}

.empty-icon {
  font-size: 2rem;
  display: block;
  margin-bottom: 0.5rem;
}

.booking-list {
  display: grid;
  gap: 1rem;
}

.booking-card {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: center;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  padding: 1rem 1.1rem;
  background: linear-gradient(180deg, #ffffff 0%, #f8fafc 100%);
  transition: border-color 0.2s ease, box-shadow 0.2s ease;
}

.booking-card.live {
  border-color: #a5b4fc;
  box-shadow: 0 0 0 1px rgba(99, 102, 241, 0.12);
}

.booking-top {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 0.75rem;
}

.booking-card h3 {
  margin: 0 0 0.35rem;
}

.countdown {
  display: inline-flex;
  align-items: center;
  gap: 0.3rem;
  padding: 0.25rem 0.55rem;
  border-radius: 999px;
  font-size: 0.78rem;
  font-weight: 700;
  white-space: nowrap;
  flex-shrink: 0;
}

.countdown-icon {
  font-size: 0.85rem;
}

.countdown--calm {
  background: #ecfdf5;
  color: #047857;
}

.countdown--soon {
  background: #fff7ed;
  color: #c2410c;
}

.countdown--urgent {
  background: #fef2f2;
  color: #b91c1c;
  animation: pulse 1s ease-in-out infinite;
}

.countdown--expired {
  background: #f3f4f6;
  color: #6b7280;
}

@keyframes pulse {
  0%,
  100% {
    opacity: 1;
  }
  50% {
    opacity: 0.7;
  }
}

.badge {
  display: inline-block;
  background: #dbeafe;
  color: #1d4ed8;
  padding: 0.2rem 0.55rem;
  border-radius: 999px;
  font-size: 0.82rem;
  font-weight: 600;
}

.live-badge {
  display: inline-block;
  margin-left: 0.45rem;
  background: #ede9fe;
  color: #6d28d9;
  padding: 0.2rem 0.55rem;
  border-radius: 999px;
  font-size: 0.78rem;
  font-weight: 700;
}

.location {
  margin: 0.35rem 0;
  color: #5b21b6;
  font-size: 0.88rem;
}

.time {
  margin: 0.15rem 0 0;
  color: #4b5563;
  font-size: 0.92rem;
}

.actions {
  display: flex;
  gap: 0.5rem;
  flex-shrink: 0;
}

button {
  border: none;
  border-radius: 8px;
  padding: 0.55rem 0.9rem;
  cursor: pointer;
  font-weight: 600;
}

button.secondary {
  background: #eef2ff;
  color: #3730a3;
}

button.danger {
  background: #fee2e2;
  color: #991b1b;
}

@media (max-width: 720px) {
  .booking-card {
    flex-direction: column;
    align-items: stretch;
  }

  .booking-top {
    flex-direction: column;
    align-items: flex-start;
  }

  .actions {
    justify-content: flex-end;
  }
}
</style>
