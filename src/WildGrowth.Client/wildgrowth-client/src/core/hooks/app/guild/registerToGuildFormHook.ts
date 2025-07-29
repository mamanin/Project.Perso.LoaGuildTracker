import RegisterToGuildFormModel, { initialRegisterToGuildFormModel } from "@/core/models/guild/RegisterToGuildFormModel";
import { useCallback, useState } from "react";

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
