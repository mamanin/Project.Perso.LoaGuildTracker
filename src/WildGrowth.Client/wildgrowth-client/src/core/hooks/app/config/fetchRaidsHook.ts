import { configService } from "@/core/services/configService";
import { setRaidsState } from "@/core/stores/features/configStateSlice";
import { snackbarError } from "@/core/utils/snackbarUtil";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";
import { useDispatch } from "react-redux";

const useFetchRaids = () => {
  const dispatch = useDispatch();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['config-raids'],
    queryFn: configService.getRaids
  });

  useEffect(() => {
    if (isLoading)
      return;

    if (!isSuccess) {
      snackbarError(`Unable to retrieve the raid configurations.`);
      return;
    }

    dispatch(setRaidsState(data));
  }, [data, dispatch, isLoading, isSuccess]);

  return {
    isLoading,
    isSuccess
  };
};

export default useFetchRaids;
