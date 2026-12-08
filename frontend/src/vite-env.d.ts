/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** URL base de la API. En producción debe apuntar al backend HTTPS de Render. */
  readonly VITE_API_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
