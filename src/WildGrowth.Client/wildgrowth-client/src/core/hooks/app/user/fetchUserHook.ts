import { useMutation } from '@tanstack/react-query';
import { useDispatch } from 'react-redux';
import { userService } from '@/core/services/userService.ts';
import { setUser } from '@/core/stores/features/userStateSlice.ts';
import { snackbarError } from '@/core/utils/snackbarUtil.ts';

const useFetchUser = () => {
  const dispatch = useDispatch();

  const { isPending, mutate } = useMutation({
    mutationFn: userService.get,
    onError: () => snackbarError(`Unable to retrieve the current user.`),
    onSuccess: result => dispatch(setUser(result)),
  });

  return {
    fetch: mutate,
    isPending,
  };
};

export default useFetchUser;
