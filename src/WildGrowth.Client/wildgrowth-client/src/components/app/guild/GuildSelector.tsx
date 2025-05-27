import SelectInputField from "../../shared/SelectInputField.tsx";
import { useCallback, useMemo } from "react";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import RegisterGuildDialog from "../dialogs/RegisterGuildDialog/RegisterGuildDialog.tsx";
import { Box, MenuItem } from "@mui/material";
import SettingsIcon from '@mui/icons-material/Settings';
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";
import useDialogParent from "../../../core/hooks/common/dialogParentHook.ts";
import useFetchGuilds from "../../../core/hooks/guild/fetchGuildsHook.ts";
import useGuildHandler from "../../../core/stores/handlers/guildHandler.ts";
import GuildDialogRef from "../../../core/models/guild/GuildDialogRef.ts";

const GuildSelector = () => {
  const { dialogRef: registerGuildDialog, handleDialog: handleRegisterGuildDialog } = useDialogParent<GuildDialogRef>();
  const { isLoading, currentGuild, guildOptions, selectGuild } = useGuildSelector();

  return !isLoading && (
    <>
      <SelectInputField<string>
        value={currentGuild?.value}
        options={guildOptions}
        setValueAction={selectGuild}
        placeholder={'Select a guild...'}
        actions={(
          <Box
            className="clickable icon-hover-shadow flex justify-center ml-3"
            onClick={handleRegisterGuildDialog}>
            <SettingsIcon
              fontSize="small"/>
          </Box>
        )}
        additionalItems={[
          <MenuItem
            key={'addGuild'}
            onClick={handleRegisterGuildDialog}
            sx={{
              zIndex: zIndexConfig.frontChild
            }}>
            +
          </MenuItem>
        ]}
        style={{
          width: '16rem'
        }}/>

      <RegisterGuildDialog
        ref={registerGuildDialog}
        selectedGuild={currentGuild}
        setSelectedGuild={option => selectGuild(option.value)}/>
    </>
  );
};

const useGuildSelector = () => {
  const { guildId, guildOptions } = useSelector((state: RootState) => state.guildState);

  const { isLoading } = useFetchGuilds();
  const { selectGuild } = useGuildHandler();

  const selectHandler = useCallback(
    (value: string | undefined) => selectGuild(value ?? null),
    [selectGuild]
  );

  const currentGuild = useMemo(
    () => guildOptions.find(g => g.value === guildId),
    [guildId, guildOptions]
  );

  return {
    isLoading,
    currentGuild,
    guildOptions,
    selectGuild: selectHandler
  };
};

export default GuildSelector;
