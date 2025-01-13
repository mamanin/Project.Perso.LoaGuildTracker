import { configService } from "../services/configService.ts";
import { userService } from "../services/userService.ts";
import { setClasses, setRaids } from "../stores/features/configStateSlice.ts";
import { setUser } from "../stores/features/userStateSlice.ts";
import { useDispatch } from "react-redux";

const useConfigurationGuard = () => {
  const dispatch = useDispatch();

  const loadConfiguration = () => {
    Promise.all(
      [
        configService.getClasses(),
        configService.getRaids(),
        userService.get()
      ]
    ).then(([classes, raids, user]) => {
      dispatch(setClasses(classes.items));
      dispatch(setRaids(raids.items));
      dispatch(setUser(user));
    }).catch((error) => {
      // TODO: Handle error
      console.error(error);
    });
  };

  return {
    loadConfiguration
  };
};

export default useConfigurationGuard;
