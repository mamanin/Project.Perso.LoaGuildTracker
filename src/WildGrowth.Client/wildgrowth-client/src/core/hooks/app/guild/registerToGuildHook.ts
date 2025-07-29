import RegisterToGuildFormModel, { registerToGuildFormModelValidatorOptions } from "@/core/models/guild/RegisterToGuildFormModel";
import { guildService } from "@/core/services/guildService.ts";
import useGuildHandler from "@/core/stores/handlers/guildHandler.ts";
import { validateForm } from "@/core/utils/validationUtil";
import { useMutation } from "@tanstack/react-query";
import { useCallback } from "react";

const useRegisterToGuild = () => {
  const { registerGuild } = useGuildHandler();

  const validate = useCallback(
    (guild: RegisterToGuildFormModel) => validateForm(registerToGuildFormModelValidatorOptions(guild)),
    []
  );

  const { isPending, mutate } = useMutation({
    mutationFn: guildService.registerToGuild,
    onSuccess: (guild) => registerGuild({
      value: guild.id,
      label: guild.name
    })
  });

  return {
    isPending,
    registerToGuild: mutate,
    validate
  };
};

export default useRegisterToGuild;
