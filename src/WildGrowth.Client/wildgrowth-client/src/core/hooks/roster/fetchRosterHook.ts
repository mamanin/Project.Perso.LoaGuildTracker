import useRosterHandler from "../../stores/handlers/rosterHandler.ts";
import { characterService } from "../../services/characterService.ts";
import { useEffect } from "react";
import { useQuery } from "@tanstack/react-query";

const useFetchRoster = () => {
  const { setCharacters } = useRosterHandler();
  
  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster'],
    queryFn: characterService.getRosterCharacters
  });

  useEffect(() => {
    if (!isSuccess) return;
    
    setCharacters(data);
  }, [isSuccess, data, setCharacters]);

  return {
    isLoading
  };
};

export default useFetchRoster;
