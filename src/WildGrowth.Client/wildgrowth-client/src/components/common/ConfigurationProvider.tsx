import React, { useEffect, useState } from "react";
import useFetchClasses from "../../core/hooks/config/fetchClassesHook.ts";
import useFetchRaids from "../../core/hooks/config/fetchRaidsHook.ts";

type ConfigurationProviderProps = {
  children: React.JSX.Element;
}

const ConfigurationProvider = (props: ConfigurationProviderProps) => {
  const { isReady, isError } = useConfigurationProvider();
  
  if (isError) {
    return <>TODO: error load config</>;
  }
  
  return isReady 
      ? props.children 
      : <>TODO: loader</>;
};

const useConfigurationProvider = () => {
  const [isReady, setIsReady] = useState<boolean>(false);
  const [isError, setIsError] = useState<boolean>(false);

  const { isLoading: isClassesLoading, isSuccess: isClassesSuccess } = useFetchClasses();
  const { isLoading: isRaidsLoading, isSuccess: isRaidsSuccess } = useFetchRaids();

  useEffect(() => {
    if (isClassesLoading && isRaidsLoading)
      return;
    
    if (!isClassesSuccess || !isRaidsSuccess){
      setIsError(true);
      return;
    }
    
    setIsReady(true);
  }, [isClassesLoading, isClassesSuccess, isRaidsLoading, isRaidsSuccess]);

  return { 
    isReady,
    isError
  };
};

export default ConfigurationProvider;
