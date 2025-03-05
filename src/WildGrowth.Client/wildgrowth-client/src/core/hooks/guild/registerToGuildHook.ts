import { useCallback } from "react";
import RegisterToGuildFormModel, { registerToGuildFormModelValidatorOptions } from "../../models/guild/RegisterToGuildFormModel.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { guildService } from "../../services/guildService.ts";
import { validateForm } from "../../utils/validationUtil.ts";
import { useMutation } from "@tanstack/react-query";

const useRegisterToGuild = () => {
  const { registerGuild } = useGuildHandler();

  const validate = useCallback(
    (guild: RegisterToGuildFormModel) => validateForm(registerToGuildFormModelValidatorOptions(guild)),
    []
  );
  
  const { isPending, mutate } = useMutation({
    mutationFn: guildService.registerToGuild,
    onSuccess: (guild) =>
      registerGuild({
        label: guild.name,
        value: guild.id
      })
  })

  return {
    isPending,
    registerToGuild: mutate,
    validate
  };
};

export default useRegisterToGuild;
