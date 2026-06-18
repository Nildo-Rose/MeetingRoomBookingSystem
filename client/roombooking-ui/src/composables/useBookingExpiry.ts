import { onMounted, onUnmounted, ref } from 'vue'
import type { Booking } from '../types'
import { getRemainingMs } from '../utils/countdown'

/** Ticks every second and fires once per booking when its end time is reached. */
export function useBookingExpiry(
  getBookings: () => Booking[],
  onExpired: (booking: Booking) => void,
) {
  const now = ref(Date.now())
  const handledIds = new Set<string>()
  let timer: ReturnType<typeof setInterval> | null = null

  function checkExpired() {
    now.value = Date.now()

    for (const booking of getBookings()) {
      if (handledIds.has(booking.id)) {
        continue
      }

      if (getRemainingMs(booking.endTime, now.value) <= 0) {
        handledIds.add(booking.id)
        onExpired(booking)
      }
    }
  }

  onMounted(() => {
    timer = setInterval(checkExpired, 1000)
    checkExpired()
  })

  onUnmounted(() => {
    if (timer) {
      clearInterval(timer)
    }
  })

  return { now }
}
