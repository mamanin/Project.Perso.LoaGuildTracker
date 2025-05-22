import useTrackerHandler from "../../stores/handlers/trackerHandler.ts";
import { guildService } from "../../services/guildService.ts";
import { useEffect } from "react";
import { useQuery } from "@tanstack/react-query";

const useFetchGuildTracker = (guildId: string | null) => {
  const { setGuildTracker } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['guild-tracker', guildId],
    enabled: !!guildId,
    queryFn: () => guildService.getGuildTrackers(guildId!)
  });

  useEffect(() => {
    if (!isSuccess) return;

    setGuildTracker(data);
  }, [isSuccess, data, setGuildTracker]);

  return {
    isLoading
  };
};

export default useFetchGuildTracker;
