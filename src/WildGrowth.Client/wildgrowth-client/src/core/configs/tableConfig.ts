import colorConfig from '@/core/configs/colorConfig.ts';
import type { TableConfigModelSatisfier } from '@/core/models/common/table/TableConfigModel.ts';

const tableConfig = {
  cell: {
    'icon-default': {
      builder: {
        size: 'small',
      },
      style: {
        cells: {
          backgroundColor: `${colorConfig.app.backgroundColor} !important`,
        },
      },
    },
    'label-default': {
      builder: {
        style: {
          width: '8rem !important',
        },
        variant: 'subtitle2',
      },
      style: {
        cells: {
          padding: '0.25rem 0.5rem',
          width: '9rem !important',
        },
      },
    },
    'label-fit': {
      builder: {
        style: {
          width: '3rem !important',
        },
        variant: 'subtitle2',
      },
      style: {
        cells: {
          backgroundColor: `${colorConfig.app.backgroundColor} !important`,
          padding: '0.25rem 0.5rem',
          width: '4rem !important',
        },
      },
    },
    'label-left-fixed': {
      style: {
        cells: {
          backgroundColor: `${colorConfig.app.backgroundColor} !important`,
          left: '0',
          position: 'sticky',
          zIndex: 10,
        },
      },
    },
    'label-vertical': {
      builder: {
        style: {
          maxHeight: '6rem',
          textAlign: 'center',
          width: '100% !important',
        },
        variant: 'subtitle2',
      },
      style: {
        cells: {
          padding: '0.5rem 0.25rem',
          textAlign: '-webkit-center',
          transform: 'scale(-1, -1)',
          writingMode: 'vertical-rl',
        },
      },
    },
    'tracker-default': {
      style: {
        bodyCells: {
          maxWidth: '7rem',
          minWidth: '7rem',
        },
        cells: {
          backgroundColor: `${colorConfig.app.backgroundColor} !important`,
        },
        headerCells: {
          paddingLeft: '0.5rem',
        },
      },
    },
  },
  table: {
    'table-default': {
      style: {
        container: {
          '::-webkit-scrollbar': {
            display: 'none',
          },
          '.MuiTableBody-root .MuiTableRow-root .MuiTableCell-root': {
            borderTop: `0.125rem solid ${colorConfig.app.backgroundColorLight}`,
          },
        },
      },
    },
  },
} as const satisfies TableConfigModelSatisfier;

export default tableConfig;
