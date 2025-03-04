import { useCallback } from "react";
import { guildService } from "../../services/guildService.ts";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { validateForm } from "../../utils/validationUtil.ts";
import CreateGuildFormModel, { createGuildFormModelValidatorOptions } from "../../models/guild/CreateGuildFormModel.ts";
import { useMutation } from "@tanstack/react-query";

const useCreateGuild = () => {
  const { registerGuild } = useGuildHandler();

  const validate = useCallback(
    (guild: CreateGuildFormModel) => validateForm(createGuildFormModelValidatorOptions(guild)),
    []
  );

  const { isPending, mutate } = useMutation({
    mutationFn: guildService.createGuild,
    onSuccess: (guild) =>
      registerGuild({
        label: guild.name,
        value: guild.id
      })
  });
  
  return {
    isPending,
    createGuild: mutate,
    validate
  };
};

export default useCreateGuild;
