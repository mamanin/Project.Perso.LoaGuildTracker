import TableContentModel from "@/core/models/common/table/TableContentModel.ts";
import TableOptionModel from '@/core/models/common/table/TableOptionModel.ts';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Theme, Typography } from '@mui/material';
import { SxProps } from "@mui/system";
import { ReactElement } from "react";

type DataTableProps<TData extends object, TStart, TOptions> = {
  options: TableOptionModel<TData>;
  content: TableContentModel<TData, TStart, TOptions>[];
  hideOverflow?: boolean;
  startHeaderCell?: ReactElement;
  startBodyCell?: (item: TStart, bodyDataLength: number) => ReactElement;
}

// TODO: split components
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
              props.startHeaderCell && (props.startHeaderCell)
            }
            {
              props.options._columns.map((col) => (
                !col._options.isHidden && (
                  <TableCell
                    key={`${col._key as string}-header-cell`}
                    sx={{
                      ...col._options.cells,
                      ...col._options.headerCells
                    } as SxProps<Theme>}>
                    <Typography
                      variant="subtitle2">
                      {col._label}
                    </Typography>
                  </TableCell>
                )
              ))
            }
          </TableRow>
        </TableHead>
        {
          props.content.map((body) => (
            <TableBody key={body.key}>
              {
                props.startBodyCell && body.start && (
                  <TableRow>
                    {
                      props.startBodyCell(body.start, body.data.length)
                    }
                  </TableRow>
                )
              }
              {
                body.data.map((row) => (
                  <TableRow key={row[props.options._idRow] as string}>
                    {
                      props.options._columns.map((col) => (
                        !col._options.isHidden && (
                          <TableCell
                            key={`${col._key as string}-${row[props.options._idRow]}-body-cell`}
                            sx={{
                              ...col._options.cells,
                              ...col._options.bodyCells
                            } as SxProps<Theme>}>
                            {
                              col._layoutBuilder({
                                  key: col._key,
                                  item: row
                                },
                                body.options
                              )
                            }
                          </TableCell>
                        )
                      ))
                    }
                  </TableRow>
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
