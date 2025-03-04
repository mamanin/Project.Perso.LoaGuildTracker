import { guildService } from "../../services/guildService.ts";
import { useEffect } from "react";
import useGuildHandler from "../../stores/handlers/guildHandler.ts";
import { useQuery } from "@tanstack/react-query";

const useFetchGuildUserCharacters = (guildId: string | undefined) => {
  const { setCharactersInGuildFromDictionary } = useGuildHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['guild-characters', guildId],
    enabled: !!guildId,
    queryFn: () => guildService.getGuildUserCharacters(guildId!)
  });

  useEffect(() => {
    if (!isSuccess) return;

    setCharactersInGuildFromDictionary(data);
  }, [isSuccess, data, setCharactersInGuildFromDictionary]);

  return {
    isLoading
  };
};

export default useFetchGuildUserCharacters;
