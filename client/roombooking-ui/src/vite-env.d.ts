/// <reference types="vite/client" />

// Allows TypeScript to understand .vue file imports
declare module '*.vue' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<object, object, unknown>
  export default component
}

// Environment variables defined in .env (must be prefixed with VITE_)
interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
