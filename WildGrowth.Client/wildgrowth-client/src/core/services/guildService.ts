import { baseService } from "./baseService.ts";
import GuildTrackerModel from "../models/guild/GuildTrackerModel.ts";
import DictionaryItemModel from "../models/common/DictionaryItemModel.ts";

const baseServicePath = '/guilds';

const getGuilds = async () => {
  return await baseService.getRequest<DictionaryItemModel<string>>(baseServicePath);
};

const getGuildTrackers = async (guildId: string) => {
  return await baseService.getRequest<GuildTrackerModel[]>(`${baseServicePath}/${guildId}/trackers`);
};

export const guildService = {
  getGuilds,
  getGuildTrackers
};
