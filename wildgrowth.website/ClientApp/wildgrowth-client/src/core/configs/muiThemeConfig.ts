import { createTheme } from '@mui/material/styles';
import colorConfig from './colorConfig';

const muiThemeConfig = createTheme({
  palette: {
    primary: {
      main: colorConfig.primary
    },
    secondary: {
      main: colorConfig.secondary
    }
  },
  typography: {
    fontFamily: 'RobotoRegular',
    allVariants: {
      color: colorConfig.colors.white
    },
    h1: {
      fontFamily: 'RobotoBold'
    },
    h2: {
      fontFamily: 'RobotoBold'
    },
    h3: {
      fontFamily: 'RobotoBold'
    },
    h4: {
      fontFamily: 'RobotoBold'
    },
    h5: {
      fontFamily: 'RobotoBold'
    },
    h6: {
      fontFamily: 'RobotoBold'
    },
    subtitle1: { // Text light buttons
      fontWeight: 'bold',
      textDecoration: 'underline'
    },
    subtitle2: {
      fontSize: '0.8125rem',
      fontFamily: 'RobotoMedium'
    },
    body1: {},
    body2: {},
    button: {
      fontFamily: 'RobotoBold'
    },
    caption: {},
    overline: {}
  },
  components: {
    MuiTableContainer: {
      styleOverrides: {
        root: {
          position: 'relative',
        }
      }
    },
    MuiTable: {},
    MuiTableHead: {
      defaultProps: {
        color: 'primary',
      },
      styleOverrides: {
        root: {
          fontWeight: 'bold'
        }
      }
    },
    MuiTableBody: {},
    MuiTableRow: {},
    MuiTableCell: {
      styleOverrides: {
        root: {
          minWidth: '125px',
          border: 'none',
          padding: '4px 12px'
        }
      }
    }
  },
  breakpoints: {},
  zIndex: {},
  transitions: {}
});

export default muiThemeConfig;
