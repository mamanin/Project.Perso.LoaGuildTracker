import type { MiddlewareFunction } from 'react-router';

const AuthMiddleware: MiddlewareFunction = async (args, next) => {
  console.log(args);
  console.log(next);
};

export default AuthMiddleware;
