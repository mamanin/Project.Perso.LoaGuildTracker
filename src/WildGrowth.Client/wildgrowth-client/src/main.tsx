import React from 'react';
import App from './App.tsx';
import './index.css';
import { Provider } from 'react-redux';
import { store } from './core/stores/store.ts';
import { MsalProvider } from '@azure/msal-react';
import { PublicClientApplication } from '@azure/msal-browser';
import { msalConfig } from './core/configs/msalConfig.ts';
import { CssBaseline, ThemeProvider } from '@mui/material';
import muiThemeConfig from './core/configs/muiThemeConfig.ts';
import SnackBar from './components/shared/SnackBar.tsx';
import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';

// React 19 compatibility polyfill for MUI
if (!(React as any).AsyncMode) {
  (React as any).AsyncMode = React.StrictMode;
}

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
