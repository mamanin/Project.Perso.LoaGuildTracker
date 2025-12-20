import { type MiddlewareFunction, redirect } from 'react-router';
import { routesConfig } from '@/core/configs/routesConfig.ts';
import { msalService } from '@/core/services/msalService.ts';

const loginMiddleware: MiddlewareFunction = async (_args, next) => {
  const current = msalService.instance.getActiveAccount();

  if (current) throw redirect(routesConfig.appRoutes['app-guild-tracker'].path);

  await next();
};

export default loginMiddleware;
