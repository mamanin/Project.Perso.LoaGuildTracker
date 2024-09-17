import TableColumnModel from './TableColumnModel.ts';

class TableOptionModel<T> {
  idRow: string;
  columns: Array<TableColumnModel<T>>;

  constructor(
    idRow: string,
    columns: Array<TableColumnModel<T>>,
  ) {
    this.idRow = idRow;
    this.columns = columns;
  }
}

export default TableOptionModel;