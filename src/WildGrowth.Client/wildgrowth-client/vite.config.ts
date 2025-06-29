import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from "@tailwindcss/vite";

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  // eslint-disable-next-line no-undef
  const env = loadEnv(mode, process.cwd(), '');

  return {
    plugins: [
      react(),
      tailwindcss()
    ],
    server: {
      port: parseInt(env.VITE_PORT)
    },
    build: {
        outDir: 'dist',
        rollupOptions: {
            input: './index.html',
            output: {
                // // Define the output directory for the build to create smaller chunks
                // manualChunks: (id) => {
                //     // React and related packages
                //     if (id.includes('node_modules/react') || 
                //         id.includes('node_modules/react-dom') || 
                //         id.includes('node_modules/react-router')) {
                //         return 'react-vendor';
                //     }
                //    
                //     // MUI related packages
                //     if (id.includes('node_modules/@mui') || 
                //         id.includes('node_modules/@emotion')) {
                //         return 'mui-vendor';
                //     }
                //    
                //     // Auth related packages
                //     if (id.includes('node_modules/@azure/msal')) {
                //         return 'auth-vendor';
                //     }
                //    
                //     // Data management packages
                //     if (id.includes('node_modules/@reduxjs') || 
                //         id.includes('node_modules/react-redux') ||
                //         id.includes('node_modules/@tanstack/react-query')) {
                //         return 'data-vendor';
                //     }
                //    
                //     // Other common utilities
                //     if (id.includes('node_modules/axios') || 
                //         id.includes('node_modules/events')) {
                //         return 'utils-vendor';
                //     }
                // }
            }
        }
    }
  }
})
