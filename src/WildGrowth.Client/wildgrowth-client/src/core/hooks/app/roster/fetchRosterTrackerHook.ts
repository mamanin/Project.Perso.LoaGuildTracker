import { characterService } from "@/core/services/characterService";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler.ts";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";

const useFetchRosterTracker = () => {
  const { setTrackers } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster-tracker'],
    queryFn: characterService.getRosterTracker
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    setTrackers([data]);
  }, [isSuccess, data, setTrackers]);

  return {
    isLoading
  };
};

export default useFetchRosterTracker;
