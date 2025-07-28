import SelectInputField from "../../shared/SelectInputField.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import RegisterGuildDialog from "../dialogs/RegisterGuildDialog.tsx";
import { Box, MenuItem } from "@mui/material";
import SettingsIcon from '@mui/icons-material/Settings';
import useDialogParent from "../../../core/hooks/common/dialogParentHook.ts";
import useFetchGuilds from "../../../core/hooks/app/guild/fetchGuildsHook.ts";
import useGuildHandler from "../../../core/stores/handlers/guildHandler.ts";
import GuildDialogRef from "../../../core/models/guild/GuildDialogRef.ts";
import { useMemo } from "react";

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
