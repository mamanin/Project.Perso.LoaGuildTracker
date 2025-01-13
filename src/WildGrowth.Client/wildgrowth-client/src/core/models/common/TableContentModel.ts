type TableContentModel<B, D extends object> = {
  bodyKey: string;
  bodyItem: B;
  data: D[];
}

export default TableContentModel;
