import { createContext } from 'react';
import type GuildDetailsModel from '@/core/models/guild/GuildDetailsModel.ts';

const GuildDetailsModelContext = createContext<GuildDetailsModel | undefined>(undefined);

export default GuildDetailsModelContext;
