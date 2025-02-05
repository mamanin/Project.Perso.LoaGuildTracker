import CharacterModel from '../models/roster/CharacterModel.ts';
import { baseService } from "./baseService.ts";
import CharacterDisplayModel from "../models/roster/CharacterDisplayModel.ts";
import TrackerItemModel from "../models/tracker/TrackerItemModel.ts";

const baseServicePath = '/characters';

const getRosterCharacters = async () => {
  return await baseService.getRequest<CharacterModel[]>(baseServicePath);
};

const createCharacter = async (character: CharacterDisplayModel) => {
  return await baseService.postRequest<CharacterModel, CharacterDisplayModel>(baseServicePath, character);
};

const updateCharacter = async (id: string, character: CharacterDisplayModel) => {
  return await baseService.putRequest<CharacterModel, CharacterDisplayModel>(`${baseServicePath}/${id}`, character);
};

const updateCharacterTracker = async (id: string, trackerItem: TrackerItemModel) => {
  return await baseService.putRequest<never, TrackerItemModel>(`${baseServicePath}/${id}/tracker`, trackerItem);
};

export const characterService = {
  getRosterCharacters,
  createCharacter,
  updateCharacter,
  updateCharacterTracker
};
