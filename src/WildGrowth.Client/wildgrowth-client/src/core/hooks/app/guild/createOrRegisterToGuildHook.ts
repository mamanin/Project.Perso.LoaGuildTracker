import CreateOrRegisterToGuildFormModel from "@/core/models/guild/CreateOrRegisterToGuildFormModel.ts";
import GuildDetailsModel from "@/core/models/guild/GuildDetailsModel.ts";
import { guildService } from "@/core/services/guildService.ts";
import useGuildHandler from "@/core/stores/handlers/guildHandler.ts";
import { useMutation } from "@tanstack/react-query";

const useCreateOrRegisterToGuild = () => {
  const { registerGuild } = useGuildHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (form: CreateOrRegisterToGuildFormModel) => ({
      "create": () => guildService.createGuild(form),
      "register": () => guildService.registerToGuild(form),
      "init": () => Promise.resolve({} as GuildDetailsModel) // No action needed for initial state
    })[form.state](),
    onSuccess: (guild) => registerGuild({
      value: guild.id,
      label: guild.name
    })
  });

  return {
    isPending,
    createOrRegister: mutate
  };
};

export default useCreateOrRegisterToGuild;
