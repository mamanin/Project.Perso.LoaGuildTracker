import { configService } from "../../services/configService.ts";
import { userService } from "../../services/userService.ts";
import { setClasses, setRaids } from "../../stores/features/configStateSlice.ts";
import { setUser } from "../../stores/features/userStateSlice.ts";
import { useDispatch } from "react-redux";

const useConfigurationGuard = () => {
  const dispatch = useDispatch();

  const loadConfiguration = () => {
    userService
      .get()
      .then((user) => {
        Promise
          .all([
            configService.getClasses(),
            configService.getRaids()
          ])
          .then(([classes, raids]) => {
            dispatch(setClasses(classes.items));
            dispatch(setRaids(raids.items));

            dispatch(setUser(user));
          })
          .catch((error) => {
            // TODO: page error
            console.error(error);
          });
      });
  };

  return {
    loadConfiguration
  };
};

export default useConfigurationGuard;
