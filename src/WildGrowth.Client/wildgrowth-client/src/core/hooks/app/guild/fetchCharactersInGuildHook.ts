import { useQuery } from '@tanstack/react-query';
import { guildService } from '@/core/services/guildService';

const useFetchCharacterGuildRegistrations = (guildId: string | undefined) => {
  const { isLoading, data } = useQuery({
    enabled: !!guildId,
    queryFn: () => guildService.getGuildUserCharacters(guildId as string),
    queryKey: [
      'character-guild-registrations',
      guildId,
    ],
  });

  return {
    data,
    isLoading,
  };
};

export default useFetchCharacterGuildRegistrations;
