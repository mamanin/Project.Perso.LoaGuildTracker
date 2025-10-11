import { useQuery } from '@tanstack/react-query';
import { useEffect } from 'react';
import { characterService } from '@/core/services/characterService.ts';
import useRosterHandler from '@/core/stores/handlers/rosterHandler.ts';

const useFetchRoster = () => {
  const { setRoster } = useRosterHandler();

  const { isLoading, data, isSuccess } = useQuery({
    queryFn: characterService.getRoster,
    queryKey: [
      'roster',
    ],
  });

  useEffect(() => {
    if (!isSuccess) return;

    setRoster(data);
  }, [
    isSuccess,
    data,
    setRoster,
  ]);

  return {
    isLoading,
  };
};

export default useFetchRoster;
