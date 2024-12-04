import * as React from 'react';
import * as ReactDOM from 'react-dom/client';
import App from './App.tsx';
import './index.css';
import { Provider } from 'react-redux';
import { store } from './core/stores/store.ts';
import { MsalProvider } from '@azure/msal-react';
import { PublicClientApplication } from '@azure/msal-browser';
import { msalConfig } from './core/auth/msalConfig.ts';
import { CssBaseline, ThemeProvider } from '@mui/material';
import muiThemeConfig from './core/configs/muiThemeConfig.ts';
import SnackBar from './components/shared/SnackBar.tsx';

const root = ReactDOM.createRoot(
  document.getElementById('root') as HTMLElement
);

const msalInstance = new PublicClientApplication(msalConfig.config);

root.render(
  <React.StrictMode>
    <MsalProvider instance={msalInstance}>
      <Provider store={store}>
        <ThemeProvider theme={muiThemeConfig}>
          <CssBaseline/>
          <SnackBar/>
          <App/>
        </ThemeProvider>
      </Provider>
    </MsalProvider>
  </React.StrictMode>
);
