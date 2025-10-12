import { Box } from '@mui/material';
import { useEffect } from 'react';
import { useSelector } from 'react-redux';
import GuildTrackerTable from '@/components/features/tracker/GuildTrackerTable.tsx';
import Loader from '@/components/shared/Loader.tsx';
import useFetchGuildLiveTrackers from '@/core/hooks/app/guild/fetchGuildLiveTrackersHook.ts';
import useFetchGuildTracker from '@/core/hooks/app/guild/fetchGuildTrackerHook.ts';
import type { RootState } from '@/core/stores/store.ts';

const TrackerPage = () => {
  const { isLoading, disableScroll, canRenderTable } = useTrackerPage();

  return (
    <Box className={'h-full w-full p-3'} sx={{ overflow: disableScroll ? 'visible' : 'auto' }}>
      {isLoading ? <Loader /> : canRenderTable ? <GuildTrackerTable /> : undefined}
    </Box>
  );
};

const useTrackerPage = () => {
  const { guildId } = useSelector((state: RootState) => state.guildState);
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const { trackers } = useSelector((state: RootState) => state.trackerState);

  const { isLoading } = useFetchGuildTracker(guildId);
  const { closeConnection } = useFetchGuildLiveTrackers(guildId);

  useEffect(() => {
    // Close the WebSocket connection when the component unmounts
    return () => closeConnection();
  }, [closeConnection]);

  return { canRenderTable: guildId && trackers.length > 0, disableScroll: isSelecting, isLoading };
};

export default TrackerPage;
