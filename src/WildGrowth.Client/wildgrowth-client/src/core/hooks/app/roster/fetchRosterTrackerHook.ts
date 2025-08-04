import { characterService } from "@/core/services/characterService";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler.ts";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";

const useFetchRosterTracker = () => {
  const { setTrackers, clearGuildTracker } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster-tracker'],
    queryFn: characterService.getRosterTracker,
    staleTime: 0, // TODO: test
    gcTime: 0
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    setTrackers([data]);

    return () => {
      clearGuildTracker();
    }
  }, [isSuccess, data]);

  return {
    isLoading
  };
};

export default useFetchRosterTracker;
