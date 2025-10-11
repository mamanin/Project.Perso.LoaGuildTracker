import { useMutation } from '@tanstack/react-query';
import type CreateOrRegisterToGuildFormModel from '@/core/models/guild/CreateOrRegisterToGuildFormModel.ts';
import type GuildDetailsModel from '@/core/models/guild/GuildDetailsModel.ts';
import { guildService } from '@/core/services/guildService.ts';
import useGuildHandler from '@/core/stores/handlers/guildHandler.ts';

const useCreateOrRegisterToGuild = () => {
  const { registerGuild } = useGuildHandler();

  const { isPending, mutate } = useMutation({
    mutationFn: (form: CreateOrRegisterToGuildFormModel) =>
      ({
        create: () => guildService.createGuild(form),
        init: () => Promise.resolve({} as GuildDetailsModel), // No action needed for initial state
        register: () => guildService.registerToGuild(form),
      })[form.state](),
    onSuccess: guild =>
      registerGuild({
        label: guild.name,
        value: guild.id,
      }),
  });

  return {
    createOrRegister: mutate,
    isPending,
  };
};

export default useCreateOrRegisterToGuild;
