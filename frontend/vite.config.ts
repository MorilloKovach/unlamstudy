import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), 'VITE_')
  const apiUrl = env.VITE_API_URL?.trim()

  if (mode === 'production' && apiUrl === undefined) {
    console.warn(
      '[vite] VITE_API_URL no está definida: el frontend llamará a /api en el mismo origen. ' +
        'Configurala con la URL HTTPS de Render o agregá un rewrite de Vercel hacia la API.',
    )
  }

  if (mode === 'production' && apiUrl) {
    let parsed: URL
    try {
      parsed = new URL(apiUrl)
    } catch {
      throw new Error('VITE_API_URL debe ser una URL absoluta, por ejemplo https://api.onrender.com.')
    }

    if (parsed.protocol !== 'https:') {
      throw new Error('VITE_API_URL debe usar HTTPS en producción.')
    }

    if (['localhost', '127.0.0.1', '::1'].includes(parsed.hostname)) {
      throw new Error('VITE_API_URL no puede apuntar a localhost en un build de producción.')
    }
  }

  return {
    plugins: [react(), tailwindcss()],
  }
})
