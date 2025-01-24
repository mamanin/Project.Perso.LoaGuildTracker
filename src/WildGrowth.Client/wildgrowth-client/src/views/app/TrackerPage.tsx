import { Box } from '@mui/material';
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";
import { useEffect, useState } from "react";
import { guildService } from "../../core/services/guildService.ts";
import useTrackerHandler from "../../core/stores/handlers/trackerHandler.ts";
import Loader from "../../components/shared/Loader.tsx";
import TrackerTable from "../../components/app/tracker/TrackerTable.tsx";
import usePubSub from "../../core/hooks/pubSubHook.ts";
import PubSubEventModel from "../../core/models/common/PubSubEventModel.ts";

const TrackerPage = () => {
  const { setGuildTracker, liveTrackerEvent } = useTrackerHandler();
  const { connectToGuildTracker, closeWsConnection } = usePubSub();
  const { guildId } = useSelector((state: RootState) => state.guildState);
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const { userTracker } = useSelector((state: RootState) => state.trackerState);
  const [isLoading, setIsLoading] = useState<boolean>(true);

  useEffect(() => {
    if (!guildId) {
      setIsLoading(false);
      return;
    }

    guildService
      .getGuildTrackers(guildId)
      .then(setGuildTracker)
      .finally(() => setIsLoading(false));

    connectToGuildTracker(
      guildId,
      (e) =>
        liveTrackerEvent(e.message.data as PubSubEventModel)
    );

    return () => {
      setIsLoading(true);
      closeWsConnection();
    };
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
          : guildId && userTracker
            ? <TrackerTable/>
            : <></>
      }
    </Box>
  );
};

export default TrackerPage;
