import { useDispatch, useSelector } from 'react-redux';
import useTrackerUtils from '@/core/hooks/utils/trackerUtilsHook.ts';
import PubSubEventEnum from '@/core/models/common/pubsub/PubSubEventEnum.ts';
import type PubSubEventModel from '@/core/models/common/pubsub/PubSubEventModel.ts';
import type CharacterTrackerUpdatedEventModel from '@/core/models/tracker/CharacterTrackerUpdatedEventModel.ts';
import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';
import type UserTrackerModel from '@/core/models/tracker/UserTrackerModel.ts';
import type UserModel from '@/core/models/user/UserModel.ts';
import {
  setTrackersState,
  updateCharacterTrackerItemState,
} from '@/core/stores/features/trackerStateSlice.ts';
import type { RootState } from '@/core/stores/store.ts';

const useTrackerHandler = () => {
  const { user } = useSelector((state: RootState) => state.userState);
  const dispatch = useDispatch();
  const { toUserTrackerDisplayModel } = useTrackerUtils();

  const setTrackers = (trackers: UserTrackerModel[]) =>
    dispatch(
      setTrackersState(
        trackers
          .reduce<UserTrackerModel[]>((acc, item) => {
            // Put current user first
            item.userId === (user as UserModel).id ? acc.unshift(item) : acc.push(item);
            return acc;
          }, [])
          .map(toUserTrackerDisplayModel),
      ),
    );

  const updateCharacterTrackerItem = async (characterId: string, trackerItem: TrackerItemModel) =>
    dispatch(
      updateCharacterTrackerItemState({
        characterId: characterId,
        trackerItem: trackerItem,
        userId: (user as UserModel).id,
      }),
    );

  const clearGuildTracker = () => dispatch(setTrackersState([]));

  const liveTrackerEvent = (data: PubSubEventModel) => {
    console.log('Event received:', data.eventName);

    return {
      [PubSubEventEnum.CharacterTrackerUpdated]: dispatch(
        updateCharacterTrackerItemState(data as CharacterTrackerUpdatedEventModel),
      ),
      // TODO: add events
    }[data.eventName];
  };

  return {
    clearGuildTracker,
    liveTrackerEvent,
    setTrackers,
    updateCharacterTrackerItem,
  };
};

export default useTrackerHandler;
