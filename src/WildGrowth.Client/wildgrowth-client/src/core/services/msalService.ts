import { type AuthenticationResult, EventType, PublicClientApplication } from '@azure/msal-browser';
import { msalConfig } from '@/core/configs/msalConfig.ts';
import { routesConfig } from '@/core/configs/routesConfig.ts';

const instance = new PublicClientApplication(msalConfig.config);

const handleAccount = () => {
  instance.enableAccountStorageEvents();

  if (!instance.getActiveAccount() && instance.getAllAccounts().length > 0) {
    instance.setActiveAccount(instance.getActiveAccount());
  }

  instance.addEventCallback(
    event =>
      (
        ({
          [EventType.LOGIN_FAILURE]: () => {
            console.error('Login failed:', event.error);
            globalThis.location.href = routesConfig.authRoutes['login'].path;
          },
          [EventType.LOGIN_SUCCESS]: () =>
            instance.setActiveAccount((event.payload as AuthenticationResult).account),
        }) as Record<EventType, () => void>
      )[event.eventType](),
    [
      EventType.LOGIN_FAILURE,
      EventType.LOGIN_SUCCESS,
    ],
  );
};

export const msalService = {
  handleAccount,
  instance,
};
