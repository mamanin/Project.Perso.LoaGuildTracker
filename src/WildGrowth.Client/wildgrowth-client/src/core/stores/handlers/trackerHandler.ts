import useTrackerUtils from "@/core/hooks/utils/trackerUtilsHook.ts";
import PubSubEventEnum from "@/core/models/common/PubSubEventEnum.ts";
import PubSubEventModel from "@/core/models/common/PubSubEventModel.ts";
import CharacterTrackerUpdatedEventModel from "@/core/models/tracker/CharacterTrackerUpdatedEventModel.ts";
import TrackerItemModel from "@/core/models/tracker/TrackerItemModel.ts";
import UserTrackerModel from "@/core/models/tracker/UserTrackerModel.ts";
import { setTrackersState, updateCharacterTrackerItemState } from "@/core/stores/features/trackerStateSlice.ts";
import { RootState } from "@/core/stores/store.ts";
import { useCallback } from "react";
import { useDispatch, useSelector } from "react-redux";

const useTrackerHandler = () => {
  const { user } = useSelector((state: RootState) => state.userState);
  const dispatch = useDispatch();
  const { toUserTrackerDisplayModel } = useTrackerUtils();

  const setTrackers = useCallback(
    (trackers: UserTrackerModel[]) =>
      dispatch(setTrackersState(trackers
        .reduce<UserTrackerModel[]>(
          (acc, item) =>
            item.userId === user!.id
              ? [item, ...acc]
              : [...acc, item],
          [])
        .map(toUserTrackerDisplayModel)
      )),
    [dispatch, toUserTrackerDisplayModel, user]
  );

  const updateCharacterTrackerItem = useCallback(
    async (characterId: string, trackerItem: TrackerItemModel) =>
      dispatch(updateCharacterTrackerItemState({
        userId: user!.id,
        characterId: characterId,
        trackerItem: trackerItem
      })),
    [dispatch, user]
  );

  const clearGuildTracker = useCallback(
    () => dispatch(setTrackersState([])),
    [dispatch]
  );

  const liveTrackerEvent = useCallback(
    (data: PubSubEventModel) => {
      console.log('Event received:', data.eventName);

      return ({
        [PubSubEventEnum.CharacterTrackerUpdated]: dispatch(updateCharacterTrackerItemState(data as CharacterTrackerUpdatedEventModel))
        // TODO: add events
      })[data.eventName];
    },
    [dispatch]
  );

  return {
    setTrackers,
    updateCharacterTrackerItem,
    clearGuildTracker,
    liveTrackerEvent
  };
};

export default useTrackerHandler;
