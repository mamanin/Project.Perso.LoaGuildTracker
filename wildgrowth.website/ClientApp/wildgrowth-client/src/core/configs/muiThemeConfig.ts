import { createTheme } from '@mui/material/styles';
import colorConfig from './colorConfig';
import zIndexConfig from './zIndexConfig.ts';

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
    },
    MuiFormControl: {
      styleOverrides: {
        root: {
          '&:has(.MuiInputBase-input-h1)': {
            fontSize: '1.7rem',
          },
          '& .MuiInputBase-input-h1': {
            fontFamily: 'RobotoBlack',
            fontSize: '1.7rem',
            textShadow: '0 0 10px black'
          },

          '&:has(.MuiInputBase-input-h4)': {
            fontSize: '1.1rem',
          },
          '& .MuiInputBase-input-h4': {
            fontFamily: 'RobotoBold',
            fontSize: '1.1rem',
            textShadow: '0 0 8px black'
          },

          '&:has(.MuiInputBase-input-h5)': {
            fontSize: '0.9rem',
          },
          '& .MuiInputBase-input-h5': {
            fontFamily: 'RobotoBold',
            fontSize: '0.9rem',
            textShadow: '0 0 6px black'
          }
        }
      }
    },
    MuiFormLabel: {},
    MuiInputBase: {
      styleOverrides: {
        root: {
          color: colorConfig.colors.white,

          '& .MuiInputBase-inputSizeSmall': {
            padding: '0',
            borderRadius: '0',
            borderBottom: '1px solid ' + colorConfig.colors.white,
            '&:focus': {
              borderRadius: '0',
              borderBottom: '2px solid ' + colorConfig.colors.white,
            }
          },

          '& .MuiOutlinedInput-notchedOutline': {
            border: 'none',
          }
        }
      }
    },
    MuiMenu: {
      styleOverrides: {
        root: {
          zIndex: zIndexConfig.frontChild
        }
      }
    },
    MuiList: {
      styleOverrides: {
        root: {
          backgroundColor: colorConfig.app.backgroundColor,
        }
      }
    },
    MuiMenuItem: {
      styleOverrides: {
        root: {
          '&:hover': {
            backgroundColor: colorConfig.app.hoverBackgroundColor,
          }
        }
      }
    }
  },
  breakpoints: {},
  zIndex: {},
  transitions: {}
});

export default muiThemeConfig;
