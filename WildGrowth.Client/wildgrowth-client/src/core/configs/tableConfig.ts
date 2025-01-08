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
      style: {
        cells: {
          width: '9rem !important',
          padding: '0.25rem 0.5rem'
        }
      },

      fit: {
        builder: {
          variant: 'subtitle2',
          style: {
            width: '3rem !important'
          }
        } as LabelBuilderOptionsItem,
        style: {
          cells: {
            width: '4rem !important',
            padding: '0.25rem 0.5rem'
          }
        }
      }
    },
    icon: {
      style: {
        cells: {
          width: '2.5rem !important',
          padding: '0.25rem 0.5rem'
        }
      }
    },
    tracker: {
      style: {
        bodyCells: {
          minWidth: '7rem',
          maxWidth: '7rem'
        }
      }
    }
  }
};

export default tableConfig;
