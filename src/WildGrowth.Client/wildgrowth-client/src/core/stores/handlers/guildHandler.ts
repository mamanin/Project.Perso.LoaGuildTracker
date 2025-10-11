import { useDispatch, useSelector } from 'react-redux';
import type GuildOptionsModel from '@/core/models/guild/GuildOptionsModel.ts';
import { setGuildIdState, setGuildOptionsState } from '@/core/stores/features/guildStateSlice.ts';
import useTrackerHandler from '@/core/stores/handlers/trackerHandler.ts';
import type { RootState } from '@/core/stores/store.ts';

const useGuildHandler = () => {
  const { clearGuildTracker } = useTrackerHandler();
  const { guildOptions } = useSelector((state: RootState) => state.guildState);
  const dispatch = useDispatch();

  const selectGuild = (guildId?: string) => {
    clearGuildTracker();
    dispatch(setGuildIdState(guildId));
  };

  const registerGuild = (guild: GuildOptionsModel) => {
    dispatch(
      setGuildOptionsState([
        ...(guildOptions ?? []),
        guild,
      ]),
    );
    selectGuild(guild.value);
  };

  return {
    registerGuild,
    selectGuild,
  };
};

export default useGuildHandler;
