import tailwindcss from "@tailwindcss/vite";
import react from '@vitejs/plugin-react';
import { defineConfig, loadEnv } from 'vite';

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // eslint-disable-next-line no-undef
  const env = loadEnv(mode, process.cwd(), '');

  return {
    plugins: [
      react({
        babel: {
          plugins: ['babel-plugin-react-compiler'],
        },
      }),
      tailwindcss()
    ],
    resolve: {
      alias: {
        '@/core': '/src/core',
        '@/components': '/src/components',
        '@/views': '/src/views'
      }
    },
    server: {
      port: parseInt(env.VITE_PORT, 10)
    },
    build: {
      outDir: 'dist',
      chunkSizeWarningLimit: 600,
      rollupOptions: {
        input: './index.html',
        output: {
          manualChunks: {
            // React and core React ecosystem
            'react-vendor': ['react', 'react-dom', 'react-router'],

            // Redux and state management
            'redux-vendor': ['@reduxjs/toolkit', 'react-redux'],

            // Material-UI components
            'mui-vendor': ['@mui/material', '@mui/icons-material', '@emotion/react', '@emotion/styled', 'styled-components'],

            // Azure and Microsoft services
            'azure-vendor': ['@azure/msal-browser', '@azure/msal-react', '@azure/web-pubsub-client'],

            // Utility libraries
            'utils-vendor': ['axios', '@tanstack/react-query', 'events', 'ts-simple-nameof']
          }
        }
      }
    }
  };
});
