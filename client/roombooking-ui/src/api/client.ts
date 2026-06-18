import axios, { AxiosError } from 'axios'
import type { ValidationErrorResponse } from '../types'

// Shared Axios instance — all API calls go through this
const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5237/api', // From .env file
  headers: {
    'Content-Type': 'application/json',  // Send/receive JSON
  },
})

// Converts API or network errors into a user-friendly string for toasts
export function getErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    const axiosError = error as AxiosError<ValidationErrorResponse>
    const data = axiosError.response?.data

    // Prefer field-level validation errors from the API middleware
    if (data?.errors) {
      return Object.values(data.errors).flat().join(' ')
    }

    // Fall back to problem title (e.g. "Validation failed")
    if (data?.title) {
      return data.title
    }

    return axiosError.message  // Network error message
  }

  if (error instanceof Error) {
    return error.message
  }

  return 'An unexpected error occurred.'
}

export default api
