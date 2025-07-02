import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";
import { characterService } from "../../services/characterService.ts";
import useRosterHandler from "../../stores/handlers/rosterHandler.ts";

const useFetchRosterTracker = () => {
  const { setRosterTracker } = useRosterHandler();
  
  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster-tracker'],
    queryFn: characterService.getRosterTracker
  });

  useEffect(() => {
    if (!isSuccess) return;

    setRosterTracker(data);
  }, [isSuccess, data, setRosterTracker]);

  return {
    isLoading
  };
}

export default useFetchRosterTracker;
