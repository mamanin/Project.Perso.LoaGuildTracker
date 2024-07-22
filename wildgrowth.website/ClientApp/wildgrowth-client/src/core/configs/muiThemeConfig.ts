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
    fontFamily: '',
    allVariants: {
      color: colorConfig.colors.white
    },
    h1: {},
    h2: {},
    h3: {},
    h4: {},
    h5: {},
    h6: {},
    subtitle1: {
      // text buttons
      fontWeight: 'bold',
      textDecoration: 'underline'
    },
    subtitle2: {},
    body1: {},
    body2: {},
    button: {},
    caption: {},
    overline: {}
  },
  components: {},
  breakpoints: {},
  zIndex: {},
  transitions: {}
});

export default muiThemeConfig;
