import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";
import { characterService } from "../../../services/characterService.ts";
import useTrackerHandler from "../../../stores/handlers/trackerHandler.ts";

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
