import { guildService } from "../../../services/guildService.ts";
import { useQuery } from "@tanstack/react-query";

const useFetchCharacterGuildRegistrations = (guildId: string | undefined) => {
  const { isLoading, data } = useQuery({
    queryKey: ['character-guild-registrations', guildId],
    enabled: !!guildId,
    queryFn: () => guildService.getGuildUserCharacters(guildId!)
  });

  return {
    isLoading,
    data
  };
};

export default useFetchCharacterGuildRegistrations;
