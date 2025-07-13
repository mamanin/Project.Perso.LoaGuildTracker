import { createContext } from "react";
import GuildDetailsModel from "../models/guild/GuildDetailsModel.ts";

const GuildDetailsModelContext = createContext<GuildDetailsModel | undefined>(undefined);

export default GuildDetailsModelContext;
