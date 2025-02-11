type TableContentModel<B, D extends object> = {
  key: string;
  start: B;
  options: unknown;
  data: D[];
}

export default TableContentModel;
