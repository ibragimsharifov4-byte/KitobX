import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// target — адрес твоего WebApi
export default defineConfig({
  plugins: [react()],
  server: { port: 3000, proxy: { '/api': { target: 'http://localhost:5000', secure: false }, '/uploads': { target: 'http://localhost:5000', secure: false } } }
})
