import { useQuery } from '@tanstack/react-query';
import { useEffect } from 'react';
import { guildService } from '@/core/services/guildService';
import useTrackerHandler from '@/core/stores/handlers/trackerHandler';

const useFetchGuildTracker = (guildId?: string) => {
  const { setTrackers, clearGuildTracker } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    enabled: !!guildId,
    gcTime: 0,
    queryFn: () => guildService.getGuildTrackers(guildId as string),
    queryKey: [
      'guild-tracker',
      guildId,
    ],
  });

  useEffect(() => {
    if (!isSuccess) return;

    setTrackers(data);

    return () => {
      clearGuildTracker();
    };
  }, [
    isSuccess,
    data,
    setTrackers,
    clearGuildTracker,
  ]);

  return {
    isLoading,
  };
};

export default useFetchGuildTracker;
