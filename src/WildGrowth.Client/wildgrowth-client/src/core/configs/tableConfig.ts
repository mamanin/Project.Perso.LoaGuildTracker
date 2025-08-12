import colorConfig from "@/core/configs/colorConfig.ts";
import { TableConfigModelSatisfier } from "@/core/models/common/table/TableConfigModel.ts";

const tableConfig = {
  table: {
    "table-default": {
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
    "label-default": {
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
    "label-left-fixed": {
      style: {
        cells: {
          position: 'sticky',
          left: '0',
          zIndex: 10,
          backgroundColor: `${colorConfig.app.backgroundColor} !important`
        }
      }
    },
    "label-fit": {
      builder: {
        variant: 'subtitle2',
        style: {
          width: '3rem !important'
        }
      },
      style: {
        cells: {
          width: '4rem !important',
          padding: '0.25rem 0.5rem',
          backgroundColor: `${colorConfig.app.backgroundColor} !important`
        }
      }
    },
    "label-vertical": {
      builder: {
        variant: 'subtitle2',
        style: {
          maxHeight: '6rem',
          textAlign: 'center',
          width: '100% !important'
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
    "icon-default": {
      builder: {
        size: 'small'
      },
      style: {
        cells: {
          backgroundColor: `${colorConfig.app.backgroundColor} !important`
        }
      }
    },
    "tracker-default": {
      style: {
        cells: {
          backgroundColor: `${colorConfig.app.backgroundColor} !important`
        },
        headerCells: {
          paddingLeft: '0.5rem'
        },
        bodyCells: {
          minWidth: '7rem',
          maxWidth: '7rem'
        }
      }
    }
  }
} as const satisfies TableConfigModelSatisfier;

export default tableConfig;
