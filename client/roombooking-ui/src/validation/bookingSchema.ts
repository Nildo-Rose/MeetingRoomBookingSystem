import { z } from 'zod'

// Zod schema — mirrors backend FluentValidation rules for immediate UX feedback
export const bookingFormSchema = z
  .object({
    roomId: z.string().min(1, 'A room must be selected.'),
    title: z
      .string()
      .trim()
      .min(1, 'Title is required.')
      .max(200, 'Title must not exceed 200 characters.'),
    startTime: z.string().min(1, 'Start time is required.'),
    endTime: z.string().min(1, 'End time is required.'),
  })
  .refine((data) => new Date(data.startTime) < new Date(data.endTime), {
    message: 'Start time must be before end time.',
    path: ['startTime'],
  })

export type BookingFormValues = z.infer<typeof bookingFormSchema>
