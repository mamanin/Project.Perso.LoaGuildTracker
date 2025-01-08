import { Box } from '@mui/material';
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";
import { useEffect, useState } from "react";
import { guildService } from "../../core/services/guildService.ts";
import useTrackerHandler from "../../core/stores/handlers/trackerHandler.ts";
import Loader from "../../components/shared/Loader.tsx";
import TrackerTable from "../../components/app/tracker/TrackerTable.tsx";

const TrackerPage = () => {
  const { setGuildTracker } = useTrackerHandler();
  const { guildId } = useSelector((state: RootState) => state.commonState);
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const [isLoading, setIsLoading] = useState<boolean>(true);

  useEffect(() => {
    if (!guildId)
      // TODO: dispatch error
      return;

    guildService
      .getGuildTrackers(guildId)
      .then((guildTrackers) => setGuildTracker(guildTrackers))
      .finally(() => setIsLoading(false));

    return () => setIsLoading(true);
  }, [guildId]);

  return (
    <Box
      className={'w-full h-full p-3'}
      sx={{
        overflow: isSelecting ? 'visible' : 'auto'
      }}
    >
      {
        isLoading
          ? <Loader/>
          : <TrackerTable/>
      }
    </Box>
  );
};

export default TrackerPage;
