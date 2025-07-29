import { configService } from "@/core/services/configService";
import { setClassesState } from "@/core/stores/features/configStateSlice.ts";
import { snackbarError } from "@/core/utils/snackbarUtil";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";
import { useDispatch } from "react-redux";

const useFetchClasses = () => {
  const dispatch = useDispatch();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['config-classes'],
    queryFn: configService.getClasses
  });

  useEffect(() => {
    if (isLoading)
      return;

    if (!isSuccess) {
      snackbarError(`Unable to retrieve the class configurations.`);
      return;
    }

    dispatch(setClassesState(data));
  }, [data, dispatch, isLoading, isSuccess]);

  return {
    isLoading,
    isSuccess
  };
};

export default useFetchClasses;
