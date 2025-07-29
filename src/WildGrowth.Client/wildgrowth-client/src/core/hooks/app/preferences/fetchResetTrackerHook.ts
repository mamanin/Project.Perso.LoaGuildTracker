import { characterService } from "@/core/services/characterService";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler";
import { useQuery } from "@tanstack/react-query";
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
