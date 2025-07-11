import colorConfig from './colorConfig.ts';
import { TableConfigModelSatisfier } from "../models/common/TableConfigModel.ts";

const tableConfig = {
  table: {
    common: {
      style: {
        container: {
          '::-webkit-scrollbar': {
            display: 'none'
          },
          '.MuiTableBody-root .MuiTableRow-root .MuiTableCell-root': {
            borderTop: `0.125rem solid ${colorConfig.app.backgroundColorLight}`
          }
        }
      }
    }
  },
  cell: {
    leftFixed: {
      style: {
        cells: {
          position: 'sticky',
          left: '0',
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
      },
      style: {
        cells: {
          width: '9rem !important',
          padding: '0.25rem 0.5rem'
        }
      }
    },
    fitLabel: {
      builder: {
        variant: 'subtitle2',
        style: {
          width: '3rem !important'
        }
      },
      style: {
        cells: {
          width: '4rem !important',
          padding: '0.25rem 0.5rem'
        }
      }
    },
    verticalLabel: {
      builder: {
        variant: 'subtitle2',
        style: {
          maxHeight: '6rem',
          textAlign: 'center'
        }
      },
      style: {
        cells: {
          textAlign: '-webkit-center',
          writingMode: 'vertical-rl',
          transform: 'scale(-1, -1)',
          padding: '0.5rem 0.25rem'
        }
      }
    },
    icon: {
      builder: {
        size: 'small'
      },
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
} as const satisfies TableConfigModelSatisfier;

export default tableConfig;
