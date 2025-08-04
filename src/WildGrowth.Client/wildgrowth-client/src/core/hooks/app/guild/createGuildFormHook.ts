import CreateGuildFormModel, { initialCreateGuildFormModel } from "@/core/models/guild/CreateGuildFormModel";
import { useState } from "react";

const useCreateGuildFormModel = () => {
  const [form, setForm] = useState<CreateGuildFormModel>(initialCreateGuildFormModel);

  const handleStateChange = (name: string, value: string) =>
    setForm((prevState) => ({
      ...prevState,
      [name]: value
    }));

  const resetState = () =>
    setForm(initialCreateGuildFormModel);

  return {
    createGuildState: form,
    handleChange: handleStateChange,
    reset: resetState
  };
};

export default useCreateGuildFormModel;
