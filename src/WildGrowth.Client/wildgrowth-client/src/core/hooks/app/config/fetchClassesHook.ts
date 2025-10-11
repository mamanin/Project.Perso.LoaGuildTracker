import { useQuery } from '@tanstack/react-query';
import { useEffect } from 'react';
import { useDispatch } from 'react-redux';
import { configService } from '@/core/services/configService';
import { setClassesState } from '@/core/stores/features/configStateSlice.ts';
import { snackbarError } from '@/core/utils/snackbarUtil';

const useFetchClasses = () => {
  const dispatch = useDispatch();

  const { isLoading, data, isSuccess } = useQuery({
    queryFn: configService.getClasses,
    queryKey: [
      'config-classes',
    ],
  });

  useEffect(() => {
    if (isLoading) return;

    if (!isSuccess) {
      snackbarError(`Unable to retrieve the class configurations.`);
      return;
    }

    dispatch(setClassesState(data));
  }, [
    data,
    dispatch,
    isLoading,
    isSuccess,
  ]);

  return {
    isLoading,
    isSuccess,
  };
};

export default useFetchClasses;
