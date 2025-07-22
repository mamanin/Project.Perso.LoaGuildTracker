import CharacterModel from '../models/roster/CharacterModel.ts';
import { baseService } from "./abstractions/baseService.ts";
import TrackerItemModel from "../models/tracker/TrackerItemModel.ts";
import CharacterFormModel from "../models/roster/CharacterFormModel.ts";
import UserTrackerModel from "../models/tracker/UserTrackerModel.ts";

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
  return await baseService.postRequest<CharacterModel, CharacterFormModel>(baseServicePath, character);
};

const updateCharacter = async (props: { id: string, character: CharacterFormModel }) => {
  return await baseService.putRequest<CharacterModel, CharacterFormModel>(`${baseServicePath}/${props.id}`, props.character);
};

const updateCharacterTracker = async (id: string, trackerItem: TrackerItemModel) => {
  return await baseService.putRequest<never, TrackerItemModel>(`${baseServicePath}/${id}/tracker`, trackerItem);
};

const updateCharacterResetTracker = async (id: string, trackerItem: TrackerItemModel) => {
  return await baseService.putRequest<never, TrackerItemModel>(`${baseServicePath}/${id}/preferences/tracker`, trackerItem);
};

export const characterService = {
  getRoster,
  getRosterTracker,
  getResetTracker,
  createCharacter,
  updateCharacter,
  updateCharacterTracker,
  updateCharacterResetTracker
};
