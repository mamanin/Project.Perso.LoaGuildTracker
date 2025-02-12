import { useCallback, useState } from "react";

const useActionHandler = <T, > (
  action: (...props : any | null | undefined) => Promise<T>,
  onFulfilled?: ((value: T) => (void | PromiseLike<void>)) | null | undefined,
  onRejected?: ((reason: any) => (void | PromiseLike<void>)) | null | undefined,
  onFinally?: (() => void) | null | undefined) => {
  const [isLoading, setIsLoading] = useState<boolean>(true);
  
  const execute = useCallback((props?: any | null | undefined) => {
    setIsLoading(true);

    action(props)
      .then(onFulfilled)
      .catch(onRejected)
      .finally(() => {
        onFinally && onFinally();
        setIsLoading(false);
      });
  }, [action]);
  
  const forceStart = () => 
    setIsLoading(true);
  
  const forceStop = () => 
    setIsLoading(false);
  
  return {
    isLoading,
    forceStart,
    forceStop,
    execute
  }
}

export default useActionHandler;
