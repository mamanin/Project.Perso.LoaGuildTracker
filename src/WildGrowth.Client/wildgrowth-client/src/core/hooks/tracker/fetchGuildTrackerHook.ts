import useTrackerHandler from "../../stores/handlers/trackerHandler.ts";
import useActionHandler from "../common/handlerHook.ts";
import { guildService } from "../../services/guildService.ts";
import { useCallback, useMemo } from "react";

const useFetchGuildTracker = () => {
  const { setGuildTracker } = useTrackerHandler();
  
  const action = useCallback(
    (guildId: string | null) => guildService.getGuildTrackers(guildId!), 
    []
  );
  
  const handlers = useMemo(
    () => ({ 
      condition: (guildId: string | null) => !!guildId, 
      onFulfilled: setGuildTracker 
    }), 
    [setGuildTracker]
  );

  const { isLoading, execute } = useActionHandler(action, handlers);

  return {
    isLoading,
    fetchGuildTracker: execute
  };
}

export default useFetchGuildTracker;
