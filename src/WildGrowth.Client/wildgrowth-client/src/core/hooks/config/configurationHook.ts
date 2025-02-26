import { configService } from "../../services/configService.ts";
import { userService } from "../../services/userService.ts";
import { setClasses, setRaids } from "../../stores/features/configStateSlice.ts";
import { setUser } from "../../stores/features/userStateSlice.ts";
import { useDispatch } from "react-redux";
import { useCallback } from "react";

const useConfigurationGuard = () => {
  const dispatch = useDispatch();

  const loadConfiguration = useCallback(() => {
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
  }, [dispatch]);

  return {
    loadConfiguration
  };
};

export default useConfigurationGuard;
