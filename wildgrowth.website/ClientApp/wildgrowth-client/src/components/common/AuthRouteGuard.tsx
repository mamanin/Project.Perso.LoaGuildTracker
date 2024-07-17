import {Navigate} from 'react-router-dom';
import * as React from "react";
import { useMsal } from '@azure/msal-react';

type AuthRouteGuardProps = {
  redirectRoute: string;
  routeLayout: React.ReactNode;
  publicRoute?: boolean;
}

const AuthRouteGuard = (props: AuthRouteGuardProps) => {
  const { accounts} = useMsal();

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
        props.publicRoute != (accounts.length > 0)
          ? props.routeLayout
          : props.routeLayout // TODO : ": <Navigate to={props.redirectRoute} replace/>"
      }
    </>
  );
};

export default AuthRouteGuard;
