import { type MiddlewareFunction, redirect } from 'react-router';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import { msalService } from '@/core/services/msalService.ts';
import { userService } from '@/core/services/userService.ts';
import { setUser } from '@/core/stores/features/userStateSlice.ts';
import { store } from '@/core/stores/store.ts';

const authMiddleware: MiddlewareFunction = async (_args, next) => {
  const current = msalService.instance.getActiveAccount();

  if (!current) throw redirect(routesConfig.authRoutes['login'].path);

  const currentUser = store.getState().userState.user;

  if (!currentUser) {
    try {
      const result = await userService.get();

      store.dispatch(setUser(result));
    } catch {
      console.error('Failed to fetch user, redirecting to login...');
      throw redirect(routesConfig.authRoutes['login'].path);
    }
  }

  await next();
};

export default authMiddleware;
