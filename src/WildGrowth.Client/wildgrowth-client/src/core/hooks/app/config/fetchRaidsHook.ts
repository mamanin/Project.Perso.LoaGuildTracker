import { useQuery } from "@tanstack/react-query";
import { snackbarError } from "../../../utils/snackbarUtil.ts";
import { useDispatch } from "react-redux";
import { setRaidsState } from "../../../stores/features/configStateSlice.ts";
import { configService } from "../../../services/configService.ts";
import { useEffect } from "react";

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
