import CharacterModel from '../models/roster/CharacterModel.ts';
import { baseService } from "./baseService.ts";
import TrackerItemModel from "../models/tracker/TrackerItemModel.ts";
import CharacterFormModel from "../models/roster/CharacterFormModel.ts";

const baseServicePath = '/characters';

const getRosterCharacters = async () => {
  return await baseService.getRequest<CharacterModel[]>(baseServicePath);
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

export const characterService = {
  getRosterCharacters,
  createCharacter,
  updateCharacter,
  updateCharacterTracker
};
