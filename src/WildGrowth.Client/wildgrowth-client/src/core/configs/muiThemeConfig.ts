import { createTheme } from '@mui/material/styles';
import colorConfig from '@/core/configs/colorConfig.ts';
import zIndexConfig from '@/core/configs/zIndexConfig.ts';

const muiThemeConfig = createTheme({
  breakpoints: {},
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          '&.MuiButton-outlined': {
            '&:disabled': {
              color: colorConfig.colors.white,
              opacity: 0.5,
            },

            '&:hover': {
              backgroundColor: colorConfig.app.backgroundColorLight,
            },
            backgroundColor: 'inherit',
            borderColor: colorConfig.colors.white,
            borderWidth: '0.075rem',
            padding: '0.1rem 1.2rem',
          },
          color: colorConfig.colors.white,
          minHeight: '1.875rem !important',
          textTransform: 'none',
        },
      },
    },
    MuiCircularProgress: {
      styleOverrides: {
        root: {
          color: colorConfig.colors.white,
        },
      },
    },
    MuiDialog: {
      styleOverrides: {
        paper: {
          backgroundColor: colorConfig.app.backgroundColorLighter,
          color: colorConfig.colors.white,
        },
      },
    },
    MuiDialogContentText: {
      styleOverrides: {
        root: {
          color: colorConfig.colors.white,
          opacity: '0.7',
        },
      },
    },
    MuiFormControl: {
      styleOverrides: {
        root: {
          '& .MuiInputBase-input-h1': {
            fontFamily: 'RobotoBlack',
            fontSize: '1.3rem',
          },
          '& .MuiInputBase-input-h4': {
            fontFamily: 'RobotoBold',
            fontSize: '0.9rem',
          },
          '& .MuiInputBase-input-h5': {
            fontFamily: 'RobotoBold',
            fontSize: '0.8rem',
          },
          '&:has(.MuiInputBase-input-h1)': {
            fontSize: '1.3rem',
          },

          '&:has(.MuiInputBase-input-h4)': {
            fontSize: '0.9rem',
          },

          '&:has(.MuiInputBase-input-h5)': {
            fontSize: '0.8rem',
          },
        },
      },
    },
    MuiFormLabel: {},
    MuiInputBase: {
      styleOverrides: {
        root: {
          '& .MuiOutlinedInput-notchedOutline': {
            borderColor: `${colorConfig.colors.white} !important`,
          },
          '& > .MuiSelect-icon': {
            color: colorConfig.colors.white,
            right: '0.06rem',
            top: '50%',
            transform: 'translateY(-50%)',
          },

          // Select component
          '& > .MuiSelect-select': {
            paddingRight: '1.8rem !important',
          },

          // Default input
          '&:not(.MuiInputBase-sizeSmall)': {
            '& .MuiInputBase-input': {
              minWidth: '12.5rem',
              padding: '0.3rem 0.8rem',
              width: '100%',
            },
          },

          '&.Mui-disabled': {
            '& > input::placeholder': {
              color: 'white !important',
              WebkitTextFillColor: 'white !important',
            },
            color: colorConfig.colors.white,
            opacity: 0.5,
          },

          // Small input
          '&.MuiInputBase-sizeSmall': {
            '& .MuiInputBase-input': {
              '&:focus': {
                borderBottom: `0.125rem solid ${colorConfig.colors.white}`,
                borderRadius: '0',
              },
              borderBottom: `0.06rem solid ${colorConfig.colors.white}`,
              borderRadius: '0',
              padding: '0',
            },

            '& .MuiOutlinedInput-notchedOutline': {
              border: 'none',
            },
          },
          color: colorConfig.colors.white,
        },
      },
    },
    MuiList: {
      styleOverrides: {
        root: {
          backgroundColor: colorConfig.app.backgroundColor,
          maxWidth: '16rem',
          paddingBottom: '0.25rem',
          paddingTop: '0.25rem',
        },
      },
    },
    MuiMenu: {
      styleOverrides: {
        root: {
          zIndex: zIndexConfig.frontChild,
        },
      },
    },
    MuiMenuItem: {
      styleOverrides: {
        root: {
          '&:hover': {
            backgroundColor: colorConfig.app.backgroundColorLight,
          },
          '&.Mui-selected': {
            backgroundColor: `${colorConfig.app.backgroundColorLighter} !important`,
          },
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          '&:has(.MuiList-root)': {
            '&-ms-overflow-style:': {
              display: 'none',
            },
            '&::-webkit-scrollbar': {
              display: 'none',
            },
          },
        },
      },
    },
    MuiSvgIcon: {
      styleOverrides: {
        root: {
          fill: `${colorConfig.colors.white} !important`,
        },
      },
    },
    MuiTable: {},
    MuiTableBody: {},
    MuiTableCell: {
      styleOverrides: {
        root: {
          border: 'none',
          padding: '0.25rem 0.3rem',
          width: 'fit-content',
        },
      },
    },
    MuiTableContainer: {
      styleOverrides: {
        root: {
          position: 'relative',
        },
      },
    },
    MuiTableHead: {
      defaultProps: {
        color: 'primary',
      },
      styleOverrides: {
        root: {
          fontWeight: 'bold',
        },
      },
    },
    MuiTableRow: {},
  },
  palette: {
    primary: {
      main: colorConfig.primary,
    },
    secondary: {
      main: colorConfig.secondary,
    },
  },
  transitions: {},
  typography: {
    allVariants: {
      color: colorConfig.colors.white,
    },
    body1: {},
    body2: {},
    button: {
      fontFamily: 'RobotoBold',
    },
    caption: {},
    fontFamily: 'RobotoRegular',
    h1: {
      fontFamily: 'RobotoBlack',
      fontSize: '1.5rem',
      width: 'fit-content',
    },
    h2: {
      fontFamily: 'RobotoBlack',
      fontSize: '1.3rem',
      width: 'fit-content',
    },
    h3: {
      fontFamily: 'RobotoBlack',
      width: 'fit-content',
    },
    h4: {
      fontFamily: 'RobotoBold',
      fontSize: '1rem',
      width: 'fit-content',
    },
    h5: {
      fontFamily: 'RobotoBold',
      fontSize: '0.9rem',
      width: 'fit-content',
    },
    h6: {
      fontFamily: 'RobotoBold',
      width: 'fit-content',
    },
    overline: {},
    subtitle1: {
      // Text buttons

      '&:hover': {
        backgroundColor: colorConfig.app.backgroundColorLight,
      },
      backgroundColor: colorConfig.app.backgroundColor,
      borderRadius: '0.25rem',
      color: colorConfig.colors.white,
      fontSize: '0.875rem',
      fontWeight: 'bold',
      padding: '0.1rem 1.2rem',
      textDecoration: 'underline',
      textUnderlineOffset: '0.2rem',
      width: 'fit-content',
    },
    subtitle2: {
      fontFamily: 'RobotoMedium',
      fontSize: '0.8125rem',
    },
  },
  zIndex: {},
});

export default muiThemeConfig;
