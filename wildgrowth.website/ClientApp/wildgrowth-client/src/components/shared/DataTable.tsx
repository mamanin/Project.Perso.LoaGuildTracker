import TableOptionModel from '../../core/models/common/TableOptionModel.ts';
import AdvancementEnum from '../../core/models/tracker/AdvancementEnum.ts';

type DataTableProps = {
  options: TableOptionModel;
}

const DataTable = (props: DataTableProps) => {
  console.log(props);

  return (
    <>
      {
        props.options.columns[0]._label
      }
      {
        props.options.columns[0]._layoutBuilder({
          advancement: AdvancementEnum.NO
        })
      }
    </>
  )
}

export default DataTable;