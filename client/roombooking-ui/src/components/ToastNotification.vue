<script setup lang="ts">
// Animated success/error banner shown at the top of the page
defineProps<{
  title: string           // Main message (e.g. "Booking created successfully!")
  detail?: string         // Secondary line (e.g. room name and location)
  type: 'success' | 'error'
}>()

const emit = defineEmits<{
  dismiss: []  // User clicked the × button
}>()
</script>

<template>
  <div class="toast" :class="type" role="alert">
    <div class="toast-icon" aria-hidden="true">
      <span v-if="type === 'success'">✓</span>
      <span v-else>!</span>
    </div>
    <div class="toast-body">
      <p class="toast-title">{{ title }}</p>
      <p v-if="detail" class="toast-detail">{{ detail }}</p>
    </div>
    <button type="button" class="toast-dismiss" aria-label="Dismiss" @click="emit('dismiss')">
      ×
    </button>
  </div>
</template>

<style scoped>
.toast {
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  padding: 1rem 1.1rem;
  border-radius: 12px;
  margin-bottom: 1rem;
  box-shadow: 0 10px 25px rgba(15, 23, 42, 0.08);
  animation: slideIn 0.35s ease-out;
}

.toast.success {
  background: linear-gradient(135deg, #ecfdf5 0%, #d1fae5 100%);
  border: 1px solid #6ee7b7;
  color: #065f46;
}

.toast.error {
  background: linear-gradient(135deg, #fef2f2 0%, #fee2e2 100%);
  border: 1px solid #fca5a5;
  color: #991b1b;
}

.toast-icon {
  width: 2rem;
  height: 2rem;
  border-radius: 999px;
  display: grid;
  place-items: center;
  font-weight: 700;
  flex-shrink: 0;
}

.toast.success .toast-icon {
  background: #10b981;
  color: #fff;
}

.toast.error .toast-icon {
  background: #ef4444;
  color: #fff;
}

.toast-title {
  margin: 0;
  font-weight: 700;
}

.toast-detail {
  margin: 0.25rem 0 0;
  font-size: 0.9rem;
  opacity: 0.9;
}

.toast-dismiss {
  margin-left: auto;
  background: transparent;
  border: none;
  font-size: 1.4rem;
  line-height: 1;
  cursor: pointer;
  color: inherit;
  opacity: 0.6;
  padding: 0;
}

.toast-dismiss:hover {
  opacity: 1;
}

@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateY(-8px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}
</style>
