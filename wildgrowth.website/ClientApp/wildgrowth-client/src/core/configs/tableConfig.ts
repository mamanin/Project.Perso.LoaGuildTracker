import { LabelBuilderOptionsItem } from '../builders/labelBuilder.ts';
import colorConfig from './colorConfig.ts';

const tableConfig = {
  table: {
    style: {
      tableContainer: {
        '::-webkit-scrollbar': {
          display: 'none'
        },
        '.MuiTableBody-root .MuiTableRow-root .MuiTableCell-root': {
          borderTop: `0.125rem solid ${colorConfig.app.backgroundColorLight}`
        }
      }
    }
  },
  cell: {
    leftFixed: {
      style: {
        cells: {
          position: 'sticky',
          left: '-0.25px',
          zIndex: 10,
          backgroundColor: `${colorConfig.app.backgroundColor} !important`
        }
      }
    },
    label: {
      builder: {
        variant: 'subtitle2',
        style: {
          width: '8rem !important'
        }
      } as LabelBuilderOptionsItem,

      fit: {
        builder: {
          variant: 'subtitle2'
        } as LabelBuilderOptionsItem,
        style: {
          cells: {
            paddingLeft: '0.65rem',
            paddingRight: '0.65rem'
          }
        }
      }
    },
    icon: {
      style: {
        cells: {
          paddingLeft: '0.65rem',
          paddingRight: '0.65rem'
        }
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
