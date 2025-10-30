import { useQuery } from '@tanstack/react-query';
import { useEffect } from 'react';
import { characterService } from '@/core/services/characterService';
import useTrackerHandler from '@/core/stores/handlers/trackerHandler.ts';

const useFetchRosterTracker = () => {
  const { setTrackers, clearGuildTracker } = useTrackerHandler();

  const { isLoading, data, isSuccess } = useQuery({
    gcTime: 0,
    queryFn: characterService.getRosterTracker,
    queryKey: [
      'roster-tracker',
    ],
  });

  useEffect(() => {
    if (!isSuccess) return;

    setTrackers([
      data,
    ]);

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

export default useFetchRosterTracker;
