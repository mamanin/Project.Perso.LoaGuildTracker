import useWebSocket from "@/core/hooks/shared/webSocketHook.ts";
import PubSubEventModel from "@/core/models/common/pubsub/PubSubEventModel.ts";
import { guildService } from "@/core/services/guildService.ts";
import useTrackerHandler from "@/core/stores/handlers/trackerHandler";
import { useQuery } from "@tanstack/react-query";
import { useEffect } from "react";

const useFetchGuildLiveTrackers = (guildId?: string) => {
  const { startConnection, closeConnection } = useWebSocket();
  const { liveTrackerEvent } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster', guildId],
    enabled: !!guildId,
    queryFn: () => guildService.getGuildLiveTrackersConnexion(guildId!),
    retry: 3,
    retryDelay: 5000
  });

  useEffect(() => {
    if (!isSuccess)
      return;

    startConnection(
      data,
      (e) => liveTrackerEvent(e.message.data as PubSubEventModel)
    );
  }, [isSuccess, data, liveTrackerEvent, startConnection]);

  return {
    isLoading,
    closeConnection
  };
};

export default useFetchGuildLiveTrackers;
