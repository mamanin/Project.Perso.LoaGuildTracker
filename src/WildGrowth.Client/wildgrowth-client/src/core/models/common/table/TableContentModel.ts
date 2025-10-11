type TableContentModel<TData extends object, TStart, TOptions> = {
  key: string;
  data: TData[];
  start?: TStart;
  options?: TOptions;
};

export default TableContentModel;
