import type CharacterFormModel from '@/core/models/roster/CharacterFormModel.ts';
import type CharacterModel from '@/core/models/roster/CharacterModel.ts';
import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';
import type UserTrackerModel from '@/core/models/tracker/UserTrackerModel.ts';
import { baseService } from '@/core/services/abstractions/baseService.ts';

const baseServicePath = '/characters';

const getRoster = async () => {
  return await baseService.getRequest<CharacterModel[]>(baseServicePath);
};

const getRosterTracker = async () => {
  return await baseService.getRequest<UserTrackerModel>(`${baseServicePath}/trackers`);
};

const getResetTracker = async () => {
  return await baseService.getRequest<UserTrackerModel>(`${baseServicePath}/preferences/trackers`);
};

const createCharacter = async (character: CharacterFormModel) => {
  return await baseService.postRequest<CharacterModel, CharacterFormModel>(
    baseServicePath,
    character,
  );
};

const updateCharacter = async (props: { id: string; character: CharacterFormModel }) => {
  return await baseService.putRequest<CharacterModel, CharacterFormModel>(
    `${baseServicePath}/${props.id}`,
    props.character,
  );
};

const updateCharacterTracker = async (id: string, trackerItem: TrackerItemModel) => {
  return await baseService.putRequest<never, TrackerItemModel>(
    `${baseServicePath}/${id}/tracker`,
    trackerItem,
  );
};

const updateCharacterResetTracker = async (id: string, trackerItem: TrackerItemModel) => {
  return await baseService.putRequest<never, TrackerItemModel>(
    `${baseServicePath}/${id}/preferences/tracker`,
    trackerItem,
  );
};

export const characterService = {
  createCharacter,
  getResetTracker,
  getRoster,
  getRosterTracker,
  updateCharacter,
  updateCharacterResetTracker,
  updateCharacterTracker,
};
