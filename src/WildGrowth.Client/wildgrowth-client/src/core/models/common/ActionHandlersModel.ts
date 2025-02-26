type ActionHandlersModel<TIn extends [...args: any | undefined | null], TResult, > = {
  condition?: ((...args: TIn) => boolean) | null | undefined,
  onBefore?: ((...args: TIn) => void) | null | undefined,
  onFulfilled?: ((value: TResult) => (void | PromiseLike<void>)) | null | undefined,
  onRejected?: ((...args: TIn) => (void | PromiseLike<void>)) | null | undefined,
  onFinally?: ((...args: TIn) => void) | null | undefined,
}

export default ActionHandlersModel;
