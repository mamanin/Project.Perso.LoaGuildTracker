import { guildService } from "@/core/services/guildService";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";

const useFetchGuildTracker = (guildId?: string) => {
  const { setTrackers, clearGuildTracker } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['guild-tracker', guildId],
    enabled: !!guildId,
    queryFn: () => guildService.getGuildTrackers(guildId!),
    staleTime: 0, // TODO: test
    gcTime: 0,
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    setTrackers(data);

    return () => {
      clearGuildTracker();
    }
  }, [isSuccess, data]);

  return {
    isLoading
  };
};

export default useFetchGuildTracker;
