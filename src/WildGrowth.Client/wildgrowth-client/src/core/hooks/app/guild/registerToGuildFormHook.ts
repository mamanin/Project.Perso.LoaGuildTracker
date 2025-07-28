import { useCallback, useState } from "react";
import RegisterToGuildFormModel, { initialRegisterToGuildFormModel } from "../../../models/guild/RegisterToGuildFormModel.ts";

const useRegisterToGuildFormModel = () => {
  const [form, setForm] = useState<RegisterToGuildFormModel>(initialRegisterToGuildFormModel);

  const handleStateChange = (name: string, value: string) =>
    setForm((prevState) => ({
      ...prevState,
      [name]: value
    }));

  const resetState = useCallback(
    () => setForm(initialRegisterToGuildFormModel),
    []
  );

  return {
    registerToGuildState: form,
    handleChange: handleStateChange,
    reset: resetState
  };
};

export default useRegisterToGuildFormModel;
