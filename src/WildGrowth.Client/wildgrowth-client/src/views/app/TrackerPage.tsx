import { Box } from '@mui/material';
import { useSelector } from "react-redux";
import { RootState } from "../../core/stores/store.ts";
import { useEffect } from "react";
import { guildService } from "../../core/services/guildService.ts";
import useTrackerHandler from "../../core/stores/handlers/trackerHandler.ts";
import Loader from "../../components/shared/Loader.tsx";
import TrackerTable from "../../components/app/tracker/TrackerTable.tsx";
import usePubSub from "../../core/hooks/common/pubSubHook.ts";
import PubSubEventModel from "../../core/models/common/PubSubEventModel.ts";
import useActionHandler from "../../core/hooks/common/handlerHook.ts";

const TrackerPage = () => {
  const { guildId } = useSelector((state: RootState) => state.guildState);
  const { isSelecting } = useSelector((state: RootState) => state.trackerState);
  const { userTracker } = useSelector((state: RootState) => state.trackerState);
  
  const { isLoading } = useGuildTracker(guildId);
  useGuildLiveTrackers(guildId);

  return (
    <Box
      className={'w-full h-full p-3'}
      sx={{
        overflow: isSelecting ? 'visible' : 'auto'
      }}>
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

const useGuildTracker = (guildId: string | null) => {
  const { setGuildTracker } = useTrackerHandler();

  const { isLoading, forceStart, forceStop, execute } = useActionHandler(
    guildService.getGuildTrackers,
    setGuildTracker
  );
  
  useEffect(() => {
    if (!guildId) {
      forceStop();
      return;
    }

    execute(guildId);

    return () => forceStart();
  }, [guildId]);

  return {
    isLoading
  };
}

const useGuildLiveTrackers = (guildId: string | null) => {
  const { connectToGuildTracker, closeWsConnection } = usePubSub();
  const { liveTrackerEvent } = useTrackerHandler();

  useEffect(() => {
    if (!guildId)
      return;

    connectToGuildTracker(
      guildId,
      (e) =>
        liveTrackerEvent(e.message.data as PubSubEventModel)
    );

    return () => {
      closeWsConnection();
    };
  }, [guildId]);
}

export default TrackerPage;
