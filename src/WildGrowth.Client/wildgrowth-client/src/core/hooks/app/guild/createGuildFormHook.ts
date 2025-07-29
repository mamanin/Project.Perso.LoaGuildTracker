import CreateGuildFormModel, { initialCreateGuildFormModel } from "@/core/models/guild/CreateGuildFormModel";
import { useCallback, useState } from "react";

const useCreateGuildFormModel = () => {
  const [form, setForm] = useState<CreateGuildFormModel>(initialCreateGuildFormModel);

  const handleStateChange = (name: string, value: string) =>
    setForm((prevState) => ({
      ...prevState,
      [name]: value
    }));

  const resetState = useCallback(
    () => setForm(initialCreateGuildFormModel),
    []
  );

  return {
    createGuildState: form,
    handleChange: handleStateChange,
    reset: resetState
  };
};

export default useCreateGuildFormModel;
