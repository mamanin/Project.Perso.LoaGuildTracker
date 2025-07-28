import useRosterHandler from "../../../stores/handlers/rosterHandler.ts";
import { characterService } from "../../../services/characterService.ts";
import { useEffect } from "react";
import { useQuery } from "@tanstack/react-query";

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
