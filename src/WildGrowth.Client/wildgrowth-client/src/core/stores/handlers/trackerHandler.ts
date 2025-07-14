import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import UserTrackerModel from "../../models/tracker/UserTrackerModel.ts";
import { setTrackersState, updateCharacterTrackerItemState } from "../features/trackerStateSlice.ts";
import PubSubEventModel from "../../models/common/PubSubEventModel.ts";
import PubSubEventEnum from "../../models/common/PubSubEventEnum.ts";
import { useCallback } from "react";
import CharacterTrackerUpdatedEventModel from "../../models/tracker/CharacterTrackerUpdatedEventModel.ts";
import useTrackerUtils from "../../hooks/utils/trackerUtilsHook.ts";
import TrackerItemModel from "../../models/tracker/TrackerItemModel.ts";

const useTrackerHandler = () => {
  const { user } = useSelector((state: RootState) => state.userState);
  const dispatch = useDispatch();
  const { toUserTrackerDisplayModel } = useTrackerUtils();

  const setTrackers = useCallback(
    (trackers: UserTrackerModel[]) => {
      dispatch(setTrackersState(trackers
        .reduce<UserTrackerModel[]>(
          (acc, item) => 
            item.userId === user!.id 
              ? [item, ...acc] 
              : [...acc, item], 
          [])
        .map(toUserTrackerDisplayModel)
      ));
    },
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
