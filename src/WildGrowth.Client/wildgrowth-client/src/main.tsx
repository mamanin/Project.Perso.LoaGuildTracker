import SnackBar from "@/components/shared/SnackBar.tsx";
import { msalConfig } from '@/core/configs/msalConfig.ts';
import muiThemeConfig from '@/core/configs/muiThemeConfig.ts';
import { store } from '@/core/stores/store.ts';
import { PublicClientApplication } from '@azure/msal-browser';
import { MsalProvider } from '@azure/msal-react';
import { CssBaseline, ThemeProvider } from '@mui/material';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { Provider } from 'react-redux';
import App from "./App.tsx";
import './index.css';

const root = createRoot(
  document.getElementById('root') as HTMLElement
);

const msalInstance = new PublicClientApplication(msalConfig.config);
const queryClient = new QueryClient();

root.render(
  <StrictMode>
    <MsalProvider instance={msalInstance}>
      <QueryClientProvider client={queryClient}>
        <Provider store={store}>
          <ThemeProvider theme={muiThemeConfig}>
            <CssBaseline/>
            <SnackBar/>
            <App/>
          </ThemeProvider>
        </Provider>
      </QueryClientProvider>
    </MsalProvider>
  </StrictMode>
);
