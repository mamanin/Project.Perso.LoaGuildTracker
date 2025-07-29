import { characterService } from "@/core/services/characterService.ts";
import useRosterHandler from "@/core/stores/handlers/rosterHandler.ts";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";

const useFetchRoster = () => {
  const { setRoster } = useRosterHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster'],
    queryFn: characterService.getRoster
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    setRoster(data);
  }, [isSuccess, data, setRoster]);

  return {
    isLoading
  };
};

export default useFetchRoster;
