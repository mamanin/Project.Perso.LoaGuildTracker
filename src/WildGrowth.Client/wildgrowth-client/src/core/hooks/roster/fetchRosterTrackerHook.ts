import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";
import { characterService } from "../../services/characterService.ts";
import useTrackerHandler from "../../stores/handlers/trackerHandler.ts";

const useFetchRosterTracker = () => {
  const { setRosterTracker } = useTrackerHandler();
  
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
