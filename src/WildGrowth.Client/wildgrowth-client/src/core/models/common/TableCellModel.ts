type TableCellModel<T extends Record<string, any>> = {
  key: keyof T;
  item: T;
}

export default TableCellModel;
