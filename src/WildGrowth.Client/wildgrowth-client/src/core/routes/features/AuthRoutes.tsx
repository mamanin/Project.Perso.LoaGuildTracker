import { routesConfig } from "@/core/configs/routesConfig";
import { RouteModel } from "@/core/models/common/RouteModel";
import LoginPage from "@/views/auth/LoginPage";

const AuthRoutes: RouteModel[] = [
  {
    index: true,
    path: routesConfig.authRoutes["login"].path,
    element: <LoginPage/>,
    state: "login"
  }
];

export default AuthRoutes;
