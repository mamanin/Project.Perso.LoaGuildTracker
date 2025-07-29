import CreateGuildFormModel, { createGuildFormModelValidatorOptions } from "@/core/models/guild/CreateGuildFormModel";
import { guildService } from "@/core/services/guildService";
import useGuildHandler from "@/core/stores/handlers/guildHandler";
import { validateForm } from "@/core/utils/validationUtil";
import { useMutation } from "@tanstack/react-query";
import { useCallback } from "react";

const useCreateGuild = () => {
  const { registerGuild } = useGuildHandler();

  const validate = useCallback(
    (guild: CreateGuildFormModel) => validateForm(createGuildFormModelValidatorOptions(guild)),
    []
  );

  const { isPending, mutate } = useMutation({
    mutationFn: guildService.createGuild,
    onSuccess: (guild) => registerGuild({
      value: guild.id,
      label: guild.name
    })
  });

  return {
    isPending,
    createGuild: mutate,
    validate
  };
};

export default useCreateGuild;
