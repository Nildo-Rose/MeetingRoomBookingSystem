/**
 * Date/time helpers — treat all values as office wall-clock time.
 * Avoids timezone shift between datetime-local input, API, and display.
 */

/** Convert "2026-06-18T10:00" from datetime-local input to API format "2026-06-18T10:00:00" */
export function toApiDateTime(datetimeLocal: string): string {
  if (!datetimeLocal) return datetimeLocal
  return datetimeLocal.length === 16 ? `${datetimeLocal}:00` : datetimeLocal
}

/** Convert API string back to datetime-local input value "2026-06-18T10:00" */
export function toDatetimeLocalInput(value: string): string {
  if (!value) return ''
  return value.replace('Z', '').split('.')[0].slice(0, 16)
}

/** Format stored datetime for display in the booking list */
export function formatBookingDateTime(value: string): string {
  if (!value) return ''

  const date = parseBookingDateTime(value)

  return date.toLocaleString(undefined, {
    dateStyle: 'medium',
    timeStyle: 'short',
  })
}

/** Parse API wall-clock datetime string into a local Date (no timezone shift). */
export function parseBookingDateTime(value: string): Date {
  const normalized = value.replace('Z', '').split('.')[0]
  const [datePart, timePart] = normalized.split('T')
  const [year, month, day] = datePart.split('-').map(Number)
  const [hours, minutes, seconds = 0] = timePart.split(':').map(Number)
  return new Date(year, month - 1, day, hours, minutes, seconds)
}
