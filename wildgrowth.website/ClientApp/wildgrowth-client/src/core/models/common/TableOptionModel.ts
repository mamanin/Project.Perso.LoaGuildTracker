import TableColumnModel from './TableColumnModel.ts';

class TableOptionModel<T> {
  idRow: string;
  columns: TableColumnModel<T>[];

  constructor(
    idRow: string,
    columns: TableColumnModel<T>[]
  ) {
    this.idRow = idRow;
    this.columns = columns;
  }
}

export default TableOptionModel;