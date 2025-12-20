import { MsalProvider } from '@azure/msal-react';
import { CssBaseline, ThemeProvider } from '@mui/material';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { Provider } from 'react-redux';
import SnackBar from '@/components/common/SnackBar.tsx';
import muiThemeConfig from '@/core/configs/muiThemeConfig.ts';
import { store } from '@/core/stores/store.ts';
import App from './App.tsx';
import './index.css';
import { msalService } from '@/core/services/msalService.ts';

const root = createRoot(document.getElementById('root') as HTMLElement);

const queryClient = new QueryClient();

root.render(
  <StrictMode>
    <MsalProvider instance={msalService.instance}>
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
