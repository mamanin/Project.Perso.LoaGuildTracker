import { userService } from "@/core/services/userService.ts";
import { setUser } from "@/core/stores/features/userStateSlice.ts";
import { snackbarError } from "@/core/utils/snackbarUtil.ts";
import { useMutation } from "@tanstack/react-query";
import { useDispatch } from "react-redux";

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
