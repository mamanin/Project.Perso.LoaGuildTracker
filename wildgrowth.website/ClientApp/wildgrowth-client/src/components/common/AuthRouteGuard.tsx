import * as React from 'react';
import { useIsAuthenticated, useMsal } from '@azure/msal-react';
import { Navigate } from 'react-router-dom';

type AuthRouteGuardProps = {
  redirectRoute: string;
  routeLayout: React.ReactNode;
  publicRoute?: boolean;
}

const AuthRouteGuard = (props: AuthRouteGuardProps) => {
  const { instance, accounts } = useMsal();
  const isAuthenticated = useIsAuthenticated();

  console.log("window.location.href");
  console.log(window.location.href);
  console.log(window.location.href);
  console.log(window.location.href);
  console.log(instance);
  console.log(instance.getActiveAccount());
  console.log(accounts);
  console.log(isAuthenticated);

  // instance.acquireTokenSilent({
  //     account: accounts[0],
  //     forceRefresh: false,
  //     scopes: ['openid', 'profile']
  //   })
  //   .then((response) => {
  //     console.log(response);
  //   });

  instance.handleRedirectPromise().then(res => {
    console.log(res);
  })

  instance.addEventCallback((event) => {
    console.log(event);
  });

  // TODO : check instance.getActiveAccount() instead of accounts.length > 0

  return (
    <>
      {
        // publicRoute - connected   res
        //
        // true    -    true	      => not ok : redirect
        // false   -    true	      => ok
        // true    -   	false	      => ok
        // false   -   	false	      => not ok : redirect
        props.publicRoute != isAuthenticated
          ? props.routeLayout
          : <Navigate to={props.redirectRoute} replace/>
      }
    </>
  );
};

export default AuthRouteGuard;
