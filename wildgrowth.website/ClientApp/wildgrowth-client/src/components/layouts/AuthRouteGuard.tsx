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

  // TODO : only check if account is for this app instance.getActiveAccount()
  console.log("accounts AuthRouteGuard", accounts);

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
          : <Navigate to={props.redirectRoute} replace/>
      }
    </>
  );
};

export default AuthRouteGuard;
