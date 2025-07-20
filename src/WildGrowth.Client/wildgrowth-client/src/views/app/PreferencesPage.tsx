import { useState } from "react";

const PreferencesPage = () => {
  const { bool } = usePreferencesPage();

  return (
    <>{bool}</>
  );
};

const usePreferencesPage = () => {
  const [bool] = useState<boolean>(true);

  return {
    bool
  };
};

export default PreferencesPage;
