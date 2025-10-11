import { useQuery } from '@tanstack/react-query';
import { useEffect } from 'react';
import useWebSocket from '@/core/hooks/shared/webSocketHook.ts';
import type PubSubEventModel from '@/core/models/common/pubsub/PubSubEventModel.ts';
import { guildService } from '@/core/services/guildService.ts';
import useTrackerHandler from '@/core/stores/handlers/trackerHandler';

const useFetchGuildLiveTrackers = (guildId?: string) => {
  const { startConnection, closeConnection } = useWebSocket();
  const { liveTrackerEvent } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    enabled: !!guildId,
    queryFn: () => guildService.getGuildLiveTrackersConnexion(guildId as string),
    queryKey: [
      'roster',
      guildId,
    ],
    retry: 3,
    retryDelay: 5000,
  });

  useEffect(() => {
    if (!isSuccess) return;

    startConnection(data, e => liveTrackerEvent(e.message.data as PubSubEventModel));
  }, [
    isSuccess,
    data,
    liveTrackerEvent,
    startConnection,
  ]);

  return {
    closeConnection,
    isLoading,
  };
};

export default useFetchGuildLiveTrackers;
