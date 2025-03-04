import useWebSocket from "../common/webSocketHook.ts";
import useTrackerHandler from "../../stores/handlers/trackerHandler.ts";
import { useEffect } from "react";
import PubSubEventModel from "../../models/common/PubSubEventModel.ts";
import { useQuery } from "@tanstack/react-query";
import { guildService } from "../../services/guildService.ts";

const useGuildLiveTrackers = (guildId: string | null) => {
  const { startConnection, closeWsConnection } = useWebSocket();
  const { liveTrackerEvent } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryKey: ['roster', guildId],
    enabled: !!guildId,
    queryFn: async () => {
      closeWsConnection();
      return await guildService.getGuildLiveTrackersConnexion(guildId!);
    },
    retry: 3,
    retryDelay: 5000,
  });

  useEffect(() => {
    if (!isSuccess) return;

    startConnection(
      data,
      (e) => liveTrackerEvent(e.message.data as PubSubEventModel)
    );
  }, [isSuccess, data, liveTrackerEvent, startConnection]);

  return {
    isLoading
  }
}

export default useGuildLiveTrackers;
