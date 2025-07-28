import { useMutation } from "@tanstack/react-query";
import { snackbarError } from "../../../utils/snackbarUtil.ts";
import { userService } from "../../../services/userService.ts";
import { useDispatch } from "react-redux";
import { setUser } from "../../../stores/features/userStateSlice.ts";

const useFetchUser = () => {
  const dispatch = useDispatch();

  const { isPending, mutate } = useMutation({
    mutationFn: userService.get,
    onSuccess: (result) =>
      dispatch(setUser(result)),
    onError: () =>
      snackbarError(`Unable to retrieve the current user.`)
  });

  return {
    isPending,
    fetch: mutate
  };
};

export default useFetchUser;
