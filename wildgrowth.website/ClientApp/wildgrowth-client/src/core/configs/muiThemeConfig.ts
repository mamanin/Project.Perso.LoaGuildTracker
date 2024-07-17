import {createTheme} from "@mui/material/styles";
import colorConfig from "./colorConfig";

const muiThemeConfig = createTheme({
    palette: {
        primary: {
            main: colorConfig.app.primary,
        },
        secondary: {
            main: colorConfig.app.secondary,
        },
    },
    typography: {
        fontFamily: "",
        h1: {},
        h2: {},
        h3: {},
        h4: {},
        h5: {},
        h6: {},
        subtitle1: {
            // text buttons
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
