type TableCellModel<T extends object> = {
  key: keyof T;
  item: T;
}

export default TableCellModel;
