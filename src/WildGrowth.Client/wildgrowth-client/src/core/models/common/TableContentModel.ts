type TableContentModel<B, D extends object> = {
  key: string;
  start: B;
  data: D[];
}

export default TableContentModel;
