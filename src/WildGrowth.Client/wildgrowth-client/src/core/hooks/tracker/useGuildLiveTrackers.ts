import usePubSub from "../common/pubSubHook.ts";
import useTrackerHandler from "../../stores/handlers/trackerHandler.ts";
import { useEffect } from "react";
import PubSubEventModel from "../../models/common/PubSubEventModel.ts";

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

    return () => closeWsConnection();
  }, [guildId, closeWsConnection, connectToGuildTracker, liveTrackerEvent]);
}

export default useGuildLiveTrackers;
