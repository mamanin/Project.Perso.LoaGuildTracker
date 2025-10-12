type TableCellModel<TItem extends object> = {
  key: keyof TItem;
  item: TItem;
};

export default TableCellModel;
