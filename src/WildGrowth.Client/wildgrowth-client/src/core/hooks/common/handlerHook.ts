import { useCallback, useState } from "react";
import ActionHandlersModel from "../../models/common/ActionHandlersModel.ts";

const useActionHandler = <TIn extends [...args: any | undefined | null], TResult, > (
  action: (...args: TIn) => Promise<TResult>,
  handlers: ActionHandlersModel<TIn, TResult>,
  defaultIsLoading?: boolean
) => {
  const [isLoading, setIsLoading] = useState<boolean>(defaultIsLoading ?? true);

  const execute = useCallback((...args: TIn) => {
    setIsLoading(true);
    
    if (handlers.condition && !handlers.condition(...args)) {
      setIsLoading(false);
      return;
    }

    handlers.onBefore && handlers.onBefore(...args);

    action(...args)
      .then(handlers.onFulfilled)
      .catch(() =>
        handlers.onRejected && handlers.onRejected(...args))
      .finally(() => {
        handlers.onFinally && handlers.onFinally(...args);
        setIsLoading(false);
      });
  }, [action, handlers]);

  return {
    isLoading,
    execute
  }
}

export default useActionHandler;
