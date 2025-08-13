import BodyTableRow from "@/components/shared/table/BodyTableRow.tsx";
import HeaderTableCell from "@/components/shared/table/HeaderTableCell.tsx";
import TableContentModel from "@/core/models/common/table/TableContentModel.ts";
import TableOptionModel from '@/core/models/common/table/TableOptionModel.ts';
import TableStartColumnModel from "@/core/models/common/table/TableStartColumnModel.ts";
import { Table, TableBody, TableContainer, TableHead, TableRow } from '@mui/material';

type DataTableProps<TData extends object, TStart, TOptions> = {
  options: TableOptionModel<TData>;
  content: TableContentModel<TData, TStart, TOptions>[];
  hideOverflow?: boolean;
  startCol?: TableStartColumnModel<TStart>;
}

const DataTable = <TData extends object, TStart, TOptions>(props: DataTableProps<TData, TStart, TOptions>) => {
  return props.content.length && (
    <TableContainer
      className="h-fit w-full"
      sx={{
        ...props.options._options.container
      }}>
      <Table stickyHeader>
        <TableHead>
          <TableRow>
            {
              props.startCol && (props.startCol.header)
            }
            {
              props.options._columns.map((col) => !col._options.isHidden && (
                <HeaderTableCell
                  key={`${col._key as string}-header-cell`}
                  options={props.options}
                  col={col}/>
              ))
            }
          </TableRow>
        </TableHead>
        {
          props.content.map((body) => (
            <TableBody key={body.key}>
              {
                props.startCol && body.start && (
                  <TableRow>
                    {
                      props.startCol.body(body.start, body.data.length)
                    }
                  </TableRow>
                )
              }
              {
                body.data.map((row) => (
                  <BodyTableRow
                    key={row[props.options._idRow] as string}
                    options={props.options}
                    row={row}
                    bodyOptions={body.options}/>
                ))
              }
            </TableBody>
          ))
        }
      </Table>
    </TableContainer>
  );
};

export default DataTable;
