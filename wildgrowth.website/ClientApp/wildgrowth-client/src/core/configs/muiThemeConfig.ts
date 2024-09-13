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
    subtitle2: {},
    body1: {},
    body2: {
      fontSize: '0.8125rem'
    },
    button: {
      fontFamily: 'RobotoBold'
    },
    caption: {},
    overline: {}
  },
  components: {},
  breakpoints: {},
  zIndex: {},
  transitions: {}
});

export default muiThemeConfig;
