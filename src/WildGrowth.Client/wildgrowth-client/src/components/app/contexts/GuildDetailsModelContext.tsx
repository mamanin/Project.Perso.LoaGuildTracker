import GuildDetailsModel from "@/core/models/guild/GuildDetailsModel.ts";
import { createContext } from "react";

const GuildDetailsModelContext = createContext<GuildDetailsModel | undefined>(undefined);

export default GuildDetailsModelContext;
