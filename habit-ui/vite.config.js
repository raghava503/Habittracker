import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/api': 'http://localhost:5281' } },   // use YOUR API's port
  build: { outDir: '../HabitTracker.Api/wwwroot', emptyOutDir: true },

})
