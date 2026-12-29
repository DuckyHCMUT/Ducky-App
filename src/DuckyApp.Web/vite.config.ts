import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    // The browser only ever talks to one origin, so CORS is not needed.
    proxy: {
      '/api': 'http://localhost:5199',
    },
  },
});
