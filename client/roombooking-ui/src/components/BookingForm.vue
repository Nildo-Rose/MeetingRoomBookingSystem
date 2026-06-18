<script setup lang="ts">
// Create/edit booking form with Zod validation, location preview, and mini map
import { computed, reactive, ref, watch } from 'vue'
import type { Booking, MeetingRoom } from '../types'
import { bookingFormSchema, type BookingFormValues } from '../validation/bookingSchema'
import { toDatetimeLocalInput } from '../utils/datetime'
import RoomMap from './RoomMap.vue'

const props = defineProps<{
  rooms: MeetingRoom[]       // All rooms from store
  booking?: Booking | null   // Set when editing; null for create mode
  loading: boolean           // Disables submit while API call runs
}>()

const emit = defineEmits<{
  submit: [values: BookingFormValues]  // Emitted when form passes validation
  'cancel-edit': []                    // Emitted when user exits edit mode
}>()

const form = reactive<BookingFormValues>({
  roomId: '',
  title: '',
  startTime: '',
  endTime: '',
})

const fieldErrors = ref<Record<string, string>>({})  // Zod errors keyed by field name
const validationAttempted = ref(false)               // True after first submit attempt
const shakeForm = ref(false)                         // Triggers shake animation on failure
const isEditing = computed(() => !!props.booking)     // Switches form title and button text

const selectedRoom = computed(() =>
  props.rooms.find((room) => room.id === form.roomId) ?? null,
)

const hasValidationErrors = computed(() => Object.keys(fieldErrors.value).length > 0)
const validationSummary = computed(() => Object.values(fieldErrors.value))

// When parent sets booking prop (edit mode), populate form fields
watch(
  () => props.booking,
  (booking) => {
    if (booking) {
      form.roomId = booking.roomId
      form.title = booking.title
      form.startTime = toDatetimeLocalInput(booking.startTime)
      form.endTime = toDatetimeLocalInput(booking.endTime)
    } else {
      resetForm()
    }
    fieldErrors.value = {}
    validationAttempted.value = false
  },
  { immediate: true },
)

function resetForm() {
  form.roomId = props.rooms[0]?.id ?? ''
  form.title = ''
  form.startTime = ''
  form.endTime = ''
}

function clearFieldError(field: string) {
  if (fieldErrors.value[field]) {
    const { [field]: _, ...rest } = fieldErrors.value
    fieldErrors.value = rest
  }
}

function validate() {
  const result = bookingFormSchema.safeParse(form)
  if (!result.success) {
    fieldErrors.value = result.error.issues.reduce<Record<string, string>>((acc, issue) => {
      const key = String(issue.path[0] ?? 'form')
      acc[key] = issue.message
      return acc
    }, {})
    return false
  }

  fieldErrors.value = {}
  return true
}

function triggerShake() {
  shakeForm.value = true
  window.setTimeout(() => {
    shakeForm.value = false
  }, 450)
}

function handleSubmit() {
  validationAttempted.value = true

  if (!validate()) {
    triggerShake()
    return
  }

  emit('submit', { ...form })
  validationAttempted.value = false
}

function handleCancelEdit() {
  resetForm()
  fieldErrors.value = {}
  validationAttempted.value = false
  emit('cancel-edit')
}

function fieldClass(field: keyof BookingFormValues) {
  return {
    'field-invalid': validationAttempted.value && !!fieldErrors.value[field],
  }
}
</script>

<template>
  <section class="panel">
    <div class="panel-header">
      <h2>{{ isEditing ? 'Edit Booking' : 'Create Booking' }}</h2>
      <p>Book a meeting room by selecting a room, title, and time range.</p>
    </div>

    <form class="form" :class="{ shake: shakeForm }" @submit.prevent="handleSubmit">
      <div v-if="validationAttempted && hasValidationErrors" class="validation-summary" role="alert">
        <strong>Please fix the following:</strong>
        <ul>
          <li v-for="message in validationSummary" :key="message">{{ message }}</li>
        </ul>
      </div>

      <label :class="fieldClass('roomId')">
        <span class="label-text">Room</span>
        <select
          v-model="form.roomId"
          :class="fieldClass('roomId')"
          @change="clearFieldError('roomId')"
        >
          <option value="" disabled>Select a room</option>
          <option v-for="room in rooms" :key="room.id" :value="room.id">
            {{ room.name }} ({{ room.capacity }} people)
          </option>
        </select>
        <span v-if="fieldErrors.roomId" class="field-error">{{ fieldErrors.roomId }}</span>
      </label>

      <div v-if="selectedRoom" class="location-card">
        <div class="location-icon" aria-hidden="true">📍</div>
        <div>
          <p class="location-title">{{ selectedRoom.name }}</p>
          <p class="location-detail">{{ selectedRoom.location }}</p>
          <p class="location-meta">Capacity: {{ selectedRoom.capacity }} people</p>
        </div>
      </div>

      <RoomMap
        v-if="selectedRoom && rooms.length"
        :rooms="rooms"
        :highlighted-room-id="selectedRoom.id"
        height="200px"
      />

      <label :class="fieldClass('title')">
        <span class="label-text">Title</span>
        <input
          v-model="form.title"
          type="text"
          placeholder="Weekly team meeting"
          :class="fieldClass('title')"
          @input="clearFieldError('title')"
        />
        <span v-if="fieldErrors.title" class="field-error">{{ fieldErrors.title }}</span>
      </label>

      <div class="row">
        <label :class="fieldClass('startTime')">
          <span class="label-text">Start</span>
          <input
            v-model="form.startTime"
            type="datetime-local"
            :class="fieldClass('startTime')"
            @input="clearFieldError('startTime')"
          />
          <span v-if="fieldErrors.startTime" class="field-error">{{ fieldErrors.startTime }}</span>
        </label>

        <label :class="fieldClass('endTime')">
          <span class="label-text">End</span>
          <input
            v-model="form.endTime"
            type="datetime-local"
            :class="fieldClass('endTime')"
            @input="clearFieldError('endTime')"
          />
          <span v-if="fieldErrors.endTime" class="field-error">{{ fieldErrors.endTime }}</span>
        </label>
      </div>

      <div class="actions">
        <button type="submit" class="primary" :disabled="loading">
          {{ isEditing ? 'Save Changes' : 'Create Booking' }}
        </button>
        <button v-if="isEditing" type="button" class="secondary" @click="handleCancelEdit">
          Cancel Edit
        </button>
      </div>
    </form>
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

.form {
  display: grid;
  gap: 1rem;
}

.form.shake {
  animation: shake 0.45s ease-in-out;
}

label {
  display: grid;
  gap: 0.35rem;
}

.label-text {
  font-weight: 600;
}

input,
select {
  border: 2px solid #e5e7eb;
  border-radius: 10px;
  padding: 0.7rem 0.8rem;
  font: inherit;
  background: #fff;
  transition: border-color 0.2s, box-shadow 0.2s;
}

input:focus,
select:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
}

.field-invalid input,
.field-invalid select,
input.field-invalid,
select.field-invalid {
  border-color: #ef4444;
  background: #fffafa;
}

.field-invalid input:focus,
.field-invalid select:focus,
input.field-invalid:focus,
select.field-invalid:focus {
  box-shadow: 0 0 0 3px rgba(239, 68, 68, 0.15);
}

.field-error {
  color: #dc2626;
  font-size: 0.85rem;
  font-weight: 500;
}

.validation-summary {
  background: #fef2f2;
  border: 1px solid #fecaca;
  border-radius: 10px;
  padding: 0.85rem 1rem;
  color: #991b1b;
}

.validation-summary ul {
  margin: 0.5rem 0 0;
  padding-left: 1.2rem;
}

.location-card {
  display: flex;
  gap: 0.85rem;
  padding: 0.9rem 1rem;
  border-radius: 12px;
  background: linear-gradient(135deg, #eff6ff 0%, #f5f3ff 100%);
  border: 1px solid #c7d2fe;
}

.location-icon {
  font-size: 1.4rem;
  line-height: 1;
}

.location-title {
  margin: 0;
  font-weight: 700;
  color: #1e3a8a;
}

.location-detail {
  margin: 0.2rem 0 0;
  color: #4338ca;
  font-size: 0.92rem;
}

.location-meta {
  margin: 0.35rem 0 0;
  color: #64748b;
  font-size: 0.82rem;
}

.row {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 1rem;
}

.actions {
  display: flex;
  gap: 0.75rem;
}

button {
  border: none;
  border-radius: 10px;
  padding: 0.75rem 1.1rem;
  cursor: pointer;
  font-weight: 600;
}

button.primary {
  background: linear-gradient(135deg, #2563eb 0%, #4f46e5 100%);
  color: #fff;
}

button.primary:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

button.secondary {
  background: #f3f4f6;
  color: #111827;
}

@keyframes shake {
  0%,
  100% {
    transform: translateX(0);
  }
  20%,
  60% {
    transform: translateX(-6px);
  }
  40%,
  80% {
    transform: translateX(6px);
  }
}

@media (max-width: 768px) {
  .row {
    grid-template-columns: 1fr;
  }
}
</style>
