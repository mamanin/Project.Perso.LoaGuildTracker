import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import { configStateSelector } from "../selectors/configStateSelector.ts";
import CharacterTrackerModel from "../../models/tracker/CharacterTrackerModel.ts";
import UserTrackerModel from "../../models/tracker/UserTrackerModel.ts";
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import { setGuildMemberTrackers, setUserTracker, updateCharacterTrackerItem } from "../features/trackerStateSlice.ts";
import PubSubEventModel from "../../models/common/PubSubEventModel.ts";
import PubSubEventEnum from "../../models/common/PubSubEventEnum.ts";
import { useCallback } from "react";
import CharacterTrackerUpdatedEventModel from "../../models/tracker/CharacterTrackerUpdatedEventModel.ts";

const useTrackerHandler = () => {
  const { user } = useSelector((state: RootState) => state.userState);
  const { classes } = useSelector((state: RootState) => state.configState);
  const dispatch = useDispatch();

  const toCharacterTrackerDisplayModel = useCallback((character: CharacterTrackerModel): CharacterTrackerDisplayModel => ({
    ...character,
    icon: configStateSelector.getClassIcon({ classes: classes, classType: character.classType })
  }), [classes]);

  const toUserTrackerDisplayModel = useCallback((userTracker: UserTrackerModel): UserTrackerDisplayModel => ({
    ...userTracker,
    characters: userTracker.characters.map(toCharacterTrackerDisplayModel)
  }), [toCharacterTrackerDisplayModel]);
  
  const setGuildTracker = useCallback((tracker: UserTrackerModel[]) => {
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
  }, [dispatch, toUserTrackerDisplayModel, user]);

  const clearGuildTracker = useCallback(() => {
    dispatch(setUserTracker(undefined));
    dispatch(setGuildMemberTrackers([]));
  }, [dispatch]);

  const liveTrackerEvent =  useCallback((data: PubSubEventModel) => {
    switch (data.eventName) {
      case PubSubEventEnum.CharacterTrackerUpdated:
        dispatch(updateCharacterTrackerItem(data as CharacterTrackerUpdatedEventModel));
        break;
      // TODO: event : new character in tracker
      // TODO: event : remove character in tracker
      // TODO: event : new user in tracker
      default:
        console.log("Unknown event type: ", data.eventName);
        break;
    }
  }, [dispatch]);

  return {
    setGuildTracker,
    clearGuildTracker,
    liveTrackerEvent
  };
};

export default useTrackerHandler;
