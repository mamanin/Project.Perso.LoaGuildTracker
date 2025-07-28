import useTrackerHandler from "../../../stores/handlers/trackerHandler.ts";
import { useQuery } from "@tanstack/react-query";
import { characterService } from "../../../services/characterService.ts";
import { useEffect } from "react";

const useFetchResetTracker = () => {
  const { setTrackers } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster-reset-tracker'],
    queryFn: characterService.getResetTracker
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

export default useFetchResetTracker;
