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
      width: 'fit-content',
      fontFamily: 'RobotoBlack',
      fontSize: '1.7rem',
      textShadow: '0 0 10px black'
    },
    h2: {
      width: 'fit-content',
      fontFamily: 'RobotoBlack'
    },
    h3: {
      width: 'fit-content',
      fontFamily: 'RobotoBlack'
    },
    h4: {
      width: 'fit-content',
      fontFamily: 'RobotoBold',
      fontSize: '1.1rem',
      textShadow: '0 0 8px black'
    },
    h5: {
      width: 'fit-content',
      fontFamily: 'RobotoBold',
      fontSize: '0.9rem',
      textShadow: '0 0 6px black'
    },
    h6: {
      width: 'fit-content',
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
          position: 'relative'
        }
      }
    },
    MuiTable: {},
    MuiTableHead: {
      defaultProps: {
        color: 'primary'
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
