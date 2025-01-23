import { useDispatch, useSelector } from "react-redux";
import { RootState } from "../store.ts";
import { configStateSelector } from "../selectors/configStateSelector.ts";
import CharacterTrackerModel from "../../models/tracker/CharacterTrackerModel.ts";
import UserTrackerModel from "../../models/tracker/UserTrackerModel.ts";
import UserTrackerDisplayModel from "../../models/tracker/UserTrackerDisplayModel.ts";
import CharacterTrackerDisplayModel from "../../models/tracker/CharacterTrackerDisplayModel.ts";
import { setGuildMemberTrackers, setUserCharacterTrackerItem, setUserTracker } from "../features/trackerStateSlice.ts";
import UserCharacterTrackerItemModel from "../../models/tracker/UserCharacterTrackerItemModel.ts";
import { characterService } from "../../services/characterService.ts";
import PubSubEventModel from "../../models/common/PubSubEventModel.ts";
import PubSubEventEnum from "../../models/common/PubSubEventEnum.ts";

const useTrackerHandler = () => {
  const { user } = useSelector((state: RootState) => state.userState);
  const { classes } = useSelector((state: RootState) => state.configState);
  const dispatch = useDispatch();

  const toCharacterTrackerDisplayModel = (character: CharacterTrackerModel): CharacterTrackerDisplayModel => ({
    ...character,
    icon: configStateSelector.getClassIcon({ classes: classes, classType: character.classType })
  });

  const toUserTrackerDisplayModel = (userTracker: UserTrackerModel): UserTrackerDisplayModel => ({
    ...userTracker,
    characters: userTracker.characters.map(toCharacterTrackerDisplayModel)
  });

  const setGuildTracker = (tracker: UserTrackerModel[]) => {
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
  };

  const clearGuildTracker = () => {
    dispatch(setUserTracker(undefined));
    dispatch(setGuildMemberTrackers([]));
  }

  const updateUserCharacterTrackerItem = (updateTrackerItem: UserCharacterTrackerItemModel) => {
    dispatch(setUserCharacterTrackerItem(updateTrackerItem));
    characterService.updateCharacterTracker(updateTrackerItem.characterId, updateTrackerItem.trackerItem);
  }

  const liveTrackerEvent = (data: PubSubEventModel) => {
    switch (data.eventName) {
      case PubSubEventEnum.CharacterTrackerUpdated:
        dispatch(updateGuildMemberCharacterTrackerItem({
          userId: data.userId,
          characterId: data.characterId,
          trackerItem: data.trackerItem
        }));
        break;
      default:
        console.log("Unknown event type: ", data.eventName);
        break;
    }
  }

  return {
    setGuildTracker,
    clearGuildTracker,
    updateUserCharacterTrackerItem,
    liveTrackerEvent
  };
};

export default useTrackerHandler;
