import RegisterGuildDialog from "@/components/app/dialogs/RegisterGuildDialog.tsx";
import SelectInputField from "@/components/shared/SelectInputField.tsx";
import useFetchGuilds from "@/core/hooks/app/guild/fetchGuildsHook.ts";
import useDialogParent from "@/core/hooks/common/dialogParentHook.ts";
import GuildDialogRef from "@/core/models/guild/GuildDialogRef.ts";
import useGuildHandler from "@/core/stores/handlers/guildHandler.ts";
import { RootState } from "@/core/stores/store.ts";
import SettingsIcon from '@mui/icons-material/Settings';
import { Box, MenuItem } from "@mui/material";
import { useMemo } from "react";
import { useSelector } from "react-redux";

const GuildSelector = () => {
  const { dialogRef: registerGuildDialog, handleDialog: handleRegisterGuildDialog } = useDialogParent<GuildDialogRef>();
  const { isLoading, currentGuildId, guildOptions, selectGuild } = useGuildSelector();

  return !isLoading && guildOptions && (
    <>
      <SelectInputField<string>
        value={currentGuildId}
        options={guildOptions}
        setValueAction={selectGuild}
        placeholder={'Select a guild...'}
        actions={(
          <Box
            className="clickable icon-hover-shadow mb-[0.25rem]"
            onClick={handleRegisterGuildDialog}>
            <SettingsIcon
              fontSize="small"/>
          </Box>
        )}
        additionalItems={[
          <MenuItem
            key={'addGuild'}
            onClick={handleRegisterGuildDialog}>
            +
          </MenuItem>
        ]}
        style={{
          width: '16rem'
        }}/>

      <RegisterGuildDialog
        ref={registerGuildDialog}/>
    </>
  );
};

const useGuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);

  const { isLoading } = useFetchGuilds();
  const { selectGuild } = useGuildHandler();

  const currentGuildId = useMemo(
    () => guildOptions.find(x => x.value === guildId)
      ? guildId
      : undefined,
    [guildId, guildOptions]
  );

  return {
    isLoading,
    currentGuildId,
    guildOptions,
    selectGuild
  };
};

export default GuildSelector;
