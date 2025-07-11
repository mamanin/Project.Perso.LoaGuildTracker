import { Box } from '@mui/material';
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";
import Loader from "../../components/shared/Loader.tsx";
import TrackerTable from "../../components/features/tracker/TrackerTable.tsx";
import useFetchGuildTracker from "../../core/hooks/tracker/fetchGuildTrackerHook.ts";
import useGuildLiveTrackers from "../../core/hooks/tracker/guildLiveTrackersHook.ts";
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

  const { isLoading } = useFetchGuildTracker(guildId);
  const { closeConnection } = useGuildLiveTrackers(guildId);

  useEffect(() => {
    return () => closeConnection();
  }, [closeConnection]);

  return {
    isLoading,
    disableScroll: isSelecting,
    canRenderTable: guildId && userTracker
  };
};

export default TrackerPage;
