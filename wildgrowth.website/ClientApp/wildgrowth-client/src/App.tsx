import {BrowserRouter, Navigate, Route, Routes} from 'react-router-dom';
import MainLayout from './components/common/MainLayout';
import {appRoutes} from './core/routes';
import {InteractionType} from "@azure/msal-browser";
import {MsalAuthenticationTemplate, useMsal} from "@azure/msal-react";

function App() {
  const APP_ROUTE = '/app/tracker';

  const {accounts} = useMsal();

  console.log(accounts);

  return (
    <MsalAuthenticationTemplate interactionType={InteractionType.Redirect}>
      <BrowserRouter>
        <Routes>
          <Route path="/app" element={<MainLayout/>}>
            {appRoutes}
          </Route>

          <Route path="*" element={
            <Navigate to={APP_ROUTE} replace/>
          }/>
        </Routes>
      </BrowserRouter>
    </MsalAuthenticationTemplate>
  );
}

export default App;
