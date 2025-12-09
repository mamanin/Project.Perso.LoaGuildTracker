import { type AuthenticationResult, EventType, PublicClientApplication } from '@azure/msal-browser';
import { MsalProvider } from '@azure/msal-react';
import { CssBaseline, ThemeProvider } from '@mui/material';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { Provider } from 'react-redux';
import SnackBar from '@/components/common/SnackBar.tsx';
import { msalConfig } from '@/core/configs/msalConfig.ts';
import muiThemeConfig from '@/core/configs/muiThemeConfig.ts';
import { store } from '@/core/stores/store.ts';
import App from './App.tsx';
import { routesConfig } from './core/configs/routesConfig.ts';
import './index.css';

const root = createRoot(document.getElementById('root') as HTMLElement);

const msalInstance = new PublicClientApplication(msalConfig.config);
const queryClient = new QueryClient();

const initializeApp = () => {
  msalInstance
    .initialize()
    .then(() => {
      msalInstance.enableAccountStorageEvents();

      if (!msalInstance.getActiveAccount() && msalInstance.getAllAccounts().length > 0) {
        msalInstance.setActiveAccount(msalInstance.getActiveAccount());
      }

      msalInstance.addEventCallback(
        event =>
          (
            ({
              [EventType.LOGIN_FAILURE]: () => {
                console.error('Login failed:', event.error);
                globalThis.location.href = routesConfig.authRoutes['login'].path;
              },
              [EventType.LOGIN_SUCCESS]: () =>
                msalInstance.setActiveAccount((event.payload as AuthenticationResult).account),
            }) as Record<EventType, () => void>
          )[event.eventType](),
        [EventType.LOGIN_FAILURE, EventType.LOGIN_SUCCESS],
      );

      renderApp();
    })
    .catch(error => {
      console.error('MSAL initialization failed:', error);
    });
};

const renderApp = () => {
  root.render(
    <StrictMode>
      <MsalProvider instance={msalInstance}>
        <QueryClientProvider client={queryClient}>
          <Provider store={store}>
            <ThemeProvider theme={muiThemeConfig}>
              <CssBaseline />
              <SnackBar />
              <App />
            </ThemeProvider>
          </Provider>
        </QueryClientProvider>
      </MsalProvider>
    </StrictMode>,
  );
};

initializeApp();
