import { useQuery } from "@tanstack/react-query";
import { snackbarError } from "../../../utils/snackbarUtil.ts";
import { useDispatch } from "react-redux";
import { setClassesState } from "../../../stores/features/configStateSlice.ts";
import { configService } from "../../../services/configService.ts";
import { useEffect } from "react";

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
