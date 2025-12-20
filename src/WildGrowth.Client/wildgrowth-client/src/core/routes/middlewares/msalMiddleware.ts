import type { MiddlewareFunction } from 'react-router';
import { msalService } from '@/core/services/msalService.ts';

const msalMiddleware: MiddlewareFunction = async (_args, next) => {
  try {
    await msalService.instance.initialize();
    msalService.handleAccount();

    await next();
  } catch (error) {
    console.error('MSAL initialization failed:', error);
  }
};

export default msalMiddleware;
