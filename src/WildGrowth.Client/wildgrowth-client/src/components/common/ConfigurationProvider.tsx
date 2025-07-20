import { ReactElement, useEffect, useState } from "react";
import useFetchClasses from "../../core/hooks/config/fetchClassesHook.ts";
import useFetchRaids from "../../core/hooks/config/fetchRaidsHook.ts";

type ConfigurationProviderProps = {
  children: ReactElement;
}

const ConfigurationProvider = (props: ConfigurationProviderProps) => {
  const { isReady } = useConfigurationProvider();

  return isReady
    ? props.children
    : <>TODO: loader</>;
};

const useConfigurationProvider = () => {
  const [isReady, setIsReady] = useState<boolean>(false);

  const { isLoading: isClassesLoading, isSuccess: isClassesSuccess } = useFetchClasses();
  const { isLoading: isRaidsLoading, isSuccess: isRaidsSuccess } = useFetchRaids();

  useEffect(() => {
    if (isClassesLoading && isRaidsLoading)
      return;

    setIsReady(true);
  }, [isClassesLoading, isClassesSuccess, isRaidsLoading, isRaidsSuccess]);

  // TODO: manage config errors
  return {
    isReady
  };
};

export default ConfigurationProvider;
