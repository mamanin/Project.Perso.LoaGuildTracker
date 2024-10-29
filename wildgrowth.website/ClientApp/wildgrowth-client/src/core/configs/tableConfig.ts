import { LabelBuilderOptionsItem } from '../builders/labelBuilder.ts';
import colorConfig from './colorConfig.ts';

const tableConfig = {
  table: {
    style: {
      tableContainer: {
        "::-webkit-scrollbar": {
          display: "none"
        },
        ".MuiTableBody-root .MuiTableRow-root .MuiTableCell-root": {
          borderTop: '1px solid ' + colorConfig.app.backgroundColorLight,
        }
      }
    }
  },
  cell: {
    leftFixed: {
      cells: {
        position: 'sticky',
        left: 0,
        zIndex: 10,
        backgroundColor: colorConfig.app.backgroundColor,
      }
    },
    label: {
      builder: {
        variant: "subtitle2",
        style: {
          width: '9rem !important'
        }
      } as LabelBuilderOptionsItem,

      fit: {
        builder: {
          variant: "subtitle2"
        } as LabelBuilderOptionsItem
      }
    },
    tracker: {
      style: {
        bodyCells: {
          width: '8rem'
        }
      }
    }
  }
};

export default tableConfig;
