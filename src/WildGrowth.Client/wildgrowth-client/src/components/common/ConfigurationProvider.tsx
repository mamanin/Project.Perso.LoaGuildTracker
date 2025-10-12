import type { ReactElement } from 'react';
import useFetchClasses from '@/core/hooks/app/config/fetchClassesHook.ts';
import useFetchRaids from '@/core/hooks/app/config/fetchRaidsHook.ts';

type ConfigurationProviderProps = { children: ReactElement };

const ConfigurationProvider = (props: ConfigurationProviderProps) => {
  const { isLoading, isSuccess } = useConfigurationProvider();

  if (isLoading) return undefined;

  return isSuccess ? props.children : undefined; // TODO: unavailable page
};

const useConfigurationProvider = () => {
  const { isLoading: isClassesLoading, isSuccess: isClassesSuccess } = useFetchClasses();
  const { isLoading: isRaidsLoading, isSuccess: isRaidsSuccess } = useFetchRaids();

  return {
    isLoading: isClassesLoading || isRaidsLoading,
    isSuccess: isClassesSuccess && isRaidsSuccess,
  };
};

export default ConfigurationProvider;
