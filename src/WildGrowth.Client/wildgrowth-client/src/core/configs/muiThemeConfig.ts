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
      fontSize: '1.5rem'
    },
    h2: {
      width: 'fit-content',
      fontFamily: 'RobotoBlack',
      fontSize: '1.3rem'
    },
    h3: {
      width: 'fit-content',
      fontFamily: 'RobotoBlack'
    },
    h4: {
      width: 'fit-content',
      fontFamily: 'RobotoBold',
      fontSize: '1rem'
    },
    h5: {
      width: 'fit-content',
      fontFamily: 'RobotoBold',
      fontSize: '0.9rem'
    },
    h6: {
      width: 'fit-content',
      fontFamily: 'RobotoBold'
    },
    subtitle1: { // Text buttons
      color: colorConfig.colors.white,
      fontWeight: 'bold',
      fontSize: '0.875rem',
      padding: '0.1rem 1.2rem',
      width: 'fit-content',
      borderRadius: '0.25rem',
      textDecoration: 'underline',
      textUnderlineOffset: '0.2rem',
      backgroundColor: colorConfig.app.backgroundColor,

      '&:hover': {
        backgroundColor: colorConfig.app.backgroundColorLight
      }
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
    MuiSvgIcon: {
      styleOverrides: {
        root: {
          fill: `${colorConfig.colors.white} !important`
        }
      }
    },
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
          width: 'fit-content',
          padding: '0.25rem 0.3rem',
          border: 'none'
        }
      }
    },
    MuiFormControl: {
      styleOverrides: {
        root: {
          '&:has(.MuiInputBase-input-h1)': {
            fontSize: '1.3rem'
          },
          '& .MuiInputBase-input-h1': {
            fontFamily: 'RobotoBlack',
            fontSize: '1.3rem'
          },

          '&:has(.MuiInputBase-input-h4)': {
            fontSize: '0.9rem'
          },
          '& .MuiInputBase-input-h4': {
            fontFamily: 'RobotoBold',
            fontSize: '0.9rem'
          },

          '&:has(.MuiInputBase-input-h5)': {
            fontSize: '0.8rem'
          },
          '& .MuiInputBase-input-h5': {
            fontFamily: 'RobotoBold',
            fontSize: '0.8rem'
          }
        }
      }
    },
    MuiFormLabel: {},
    MuiInputBase: {
      styleOverrides: {
        root: {
          color: colorConfig.colors.white,

          '&.Mui-disabled': {
            color: colorConfig.colors.white,
            opacity: 0.5,

            '& > input::placeholder': {
              color: 'white !important',
              WebkitTextFillColor: 'white !important'
            }
          },

          '& .MuiOutlinedInput-notchedOutline': {
            borderColor: `${colorConfig.colors.white} !important`
          },

          // Default input
          '&:not(.MuiInputBase-sizeSmall)': {
            '& .MuiInputBase-input': {
              minWidth: '12.5rem',
              width: '100%',
              padding: '0.3rem 0.8rem'
            }
          },

          // Small input
          '&.MuiInputBase-sizeSmall': {
            '& .MuiInputBase-input': {
              padding: '0',
              borderRadius: '0',
              borderBottom: `0.06rem solid ${colorConfig.colors.white}`,
              '&:focus': {
                borderRadius: '0',
                borderBottom: `0.125rem solid ${colorConfig.colors.white}`
              }
            },

            '& .MuiOutlinedInput-notchedOutline': {
              border: 'none'
            }
          },

          // Select component
          '& > .MuiSelect-select': {
            paddingRight: '1.8rem !important'
          },
          '& > .MuiSelect-icon': {
            top: '50%',
            right: '0.06rem',
            color: colorConfig.colors.white,
            transform: 'translateY(-50%)'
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
    MuiPaper: {
      styleOverrides: {
        root: {
          '&:has(.MuiList-root)': {
            maxHeight: '25em',
            '&::-webkit-scrollbar': {
              display: 'none'
            },
            '&-ms-overflow-style:': {
              display: 'none'
            }
          }
        }
      }
    },
    MuiList: {
      styleOverrides: {
        root: {
          maxWidth: '16rem',
          paddingTop: '0.25rem',
          paddingBottom: '0.25rem',
          backgroundColor: colorConfig.app.backgroundColor
        }
      }
    },
    MuiMenuItem: {
      styleOverrides: {
        root: {
          '&:hover': {
            backgroundColor: colorConfig.app.backgroundColorLight
          },
          '&.Mui-selected': {
            backgroundColor: `${colorConfig.app.backgroundColorLighter} !important`
          },
        }
      }
    },
    MuiCircularProgress: {
      styleOverrides: {
        root: {
          color: colorConfig.colors.white
        }
      }
    },
    MuiDialog: {
      styleOverrides: {
        paper: {
          backgroundColor: colorConfig.app.backgroundColorLighter,
          color: colorConfig.colors.white
        }
      }
    },
    MuiDialogContentText: {
      styleOverrides: {
        root: {
          color: colorConfig.colors.white,
          opacity: '0.7'
        }
      }
    },
    MuiButton: {
      styleOverrides: {
        root: {
          minHeight: '1.875rem !important',
          color: colorConfig.colors.white,
          textTransform: 'none',

          '&.MuiButton-outlined': {
            padding: '0.1rem 1.2rem',
            borderWidth: '0.075rem',
            borderColor: colorConfig.colors.white,
            backgroundColor: 'inherit',

            '&:hover': {
              backgroundColor: colorConfig.app.backgroundColorLight
            },

            '&:disabled': {
              color: colorConfig.colors.white,
              opacity: 0.5
            }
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
