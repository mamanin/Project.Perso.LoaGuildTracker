import { Box } from '@mui/material';
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";
import { useEffect } from "react";
import Loader from "../../components/shared/Loader.tsx";
import TrackerTable from "../../components/app/tracker/TrackerTable.tsx";
import useFetchGuildTracker from "../../core/hooks/tracker/fetchGuildTrackerHook.ts";
import useGuildLiveTrackers from "../../core/hooks/tracker/useGuildLiveTrackers.ts";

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
            ? <TrackerTable/>
            : <></>
      }
    </Box>
  );
};

const useTrackerPage = () => {
  const { guildId } = useSelector((state: RootState) => state.guildState);
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const { userTracker } = useSelector((state: RootState) => state.trackerState);
  
  const { isLoading, fetchGuildTracker } = useFetchGuildTracker();
  useGuildLiveTrackers(guildId);

  useEffect(
    () => fetchGuildTracker(guildId), 
    [fetchGuildTracker, guildId]
  );
  
  return {
    isLoading,
    disableScroll: isSelecting,
    canRenderTable: guildId && userTracker
  }
};

export default TrackerPage;
