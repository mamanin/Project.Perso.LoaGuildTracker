import { Box } from '@mui/material';
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";
import Loader from "../../components/shared/Loader.tsx";
import GuildTrackerTable from "../../components/features/tracker/GuildTrackerTable.tsx";
import useFetchGuildTracker from "../../core/hooks/app/guild/fetchGuildTrackerHook.ts";
import useFetchGuildLiveTrackers from "../../core/hooks/app/guild/fetchGuildLiveTrackersHook.ts";
import { useEffect } from "react";

const TrackerPage = () => {
  const { isLoading, disableScroll, canRenderTable } = useTrackerPage();

  return (
    <Box
      className={'w-full h-full p-3'}
      sx={{
        overflow: disableScroll ? 'visible' : 'auto'
      }}>
      {
        isLoading
          ? <Loader/>
          : canRenderTable
            ? <GuildTrackerTable/>
            : <></>
      }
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

  return {
    isLoading,
    disableScroll: isSelecting,
    canRenderTable: (guildId && trackers.length > 0)
  };
};

export default TrackerPage;
