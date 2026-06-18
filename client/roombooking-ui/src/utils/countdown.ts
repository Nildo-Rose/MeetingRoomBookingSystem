import { parseBookingDateTime } from './datetime'

export { parseBookingDateTime } from './datetime'

/** Milliseconds remaining until the booking end time. Negative means expired. */
export function getRemainingMs(endTime: string, nowMs = Date.now()): number {
  return parseBookingDateTime(endTime).getTime() - nowMs
}

/** Human-readable countdown label, e.g. "2h 05m 30s". */
export function formatCountdown(remainingMs: number): string {
  const totalSeconds = Math.max(0, Math.floor(remainingMs / 1000))
  const hours = Math.floor(totalSeconds / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  const seconds = totalSeconds % 60

  const parts: string[] = []
  if (hours > 0) parts.push(`${hours}h`)
  parts.push(`${minutes.toString().padStart(2, '0')}m`)
  parts.push(`${seconds.toString().padStart(2, '0')}s`)
  return parts.join(' ')
}

export type CountdownUrgency = 'calm' | 'soon' | 'urgent' | 'expired'

/** Visual urgency bucket based on time left. */
export function getCountdownUrgency(remainingMs: number): CountdownUrgency {
  if (remainingMs <= 0) return 'expired'
  if (remainingMs <= 5 * 60 * 1000) return 'urgent'
  if (remainingMs <= 60 * 60 * 1000) return 'soon'
  return 'calm'
}
