import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import UserTrackerModel from "../../models/tracker/UserTrackerModel.ts";
import { setGuildMemberTrackers, setUserTracker, updateCharacterResetTrackerItem, updateCharacterTrackerItem } from "../features/trackerStateSlice.ts";
import PubSubEventModel from "../../models/common/PubSubEventModel.ts";
import PubSubEventEnum from "../../models/common/PubSubEventEnum.ts";
import { useCallback } from "react";
import CharacterTrackerUpdatedEventModel from "../../models/tracker/CharacterTrackerUpdatedEventModel.ts";
import useTrackerUtils from "../../hooks/utils/trackerUtilsHook.ts";
import TrackerItemModel from "../../models/tracker/TrackerItemModel.ts";
import { characterService } from "../../services/characterService.ts";

const useTrackerHandler = () => {
  const { user } = useSelector((state: RootState) => state.userState);
  const dispatch = useDispatch();
  const { toUserTrackerDisplayModel } = useTrackerUtils();

  const setRosterTracker = useCallback(
    (tracker: UserTrackerModel) => {
      dispatch(setUserTracker(toUserTrackerDisplayModel(tracker)));
    },
    [dispatch, toUserTrackerDisplayModel]
  );

  const setGuildTracker = useCallback(
    (tracker: UserTrackerModel[]) => {
      console.log("Setting guild tracker with data:", tracker);
      
      const [userTracker, guildMemberTrackers] = tracker.reduce<[UserTrackerModel | undefined, UserTrackerModel[]]>(
        (acc, item) =>
          item.userId === user!.id
            ? [item, acc[1]]
            : item.characters.length > 0
              ? [acc[0], [...acc[1], item]]
              : acc,
        [undefined, []]
      );

      if (!userTracker)
        return;

      dispatch(setUserTracker(toUserTrackerDisplayModel(userTracker)));
      dispatch(setGuildMemberTrackers(guildMemberTrackers.map(toUserTrackerDisplayModel)));
    },
    [dispatch, toUserTrackerDisplayModel, user]
  );

  const updateCharacterTracker = useCallback(
    async (characterId: string, trackerItem: TrackerItemModel) => {
      await characterService.updateCharacterTracker(characterId, trackerItem);

      dispatch(updateCharacterTrackerItem({
        userId: user!.id,
        characterId: characterId,
        trackerItem: trackerItem
      }));
    },
    [dispatch, user]
  );

  const updateCharacterResetTracker = useCallback(
    async (characterId: string, trackerItem: TrackerItemModel) => {
      await characterService.updateCharacterResetTracker(characterId, trackerItem);

      dispatch(updateCharacterResetTrackerItem({
        userId: user!.id,
        characterId: characterId,
        trackerItem: trackerItem
      }));
    },
    [dispatch, user]
  );

  const clearGuildTracker = useCallback(
    () => {
      dispatch(setGuildMemberTrackers([]));
    },
    [dispatch]
  );

  const liveTrackerEvent = useCallback(
    (data: PubSubEventModel) => {
      console.log('Event received:', data.eventName);

      return ({
        [PubSubEventEnum.CharacterTrackerUpdated]: dispatch(updateCharacterTrackerItem(data as CharacterTrackerUpdatedEventModel))
        // TODO: add events
      })[data.eventName];
    },
    [dispatch]
  );

  return {
    setRosterTracker,
    setGuildTracker,
    updateCharacterTracker,
    updateCharacterResetTracker,
    clearGuildTracker,
    liveTrackerEvent
  };
};

export default useTrackerHandler;
