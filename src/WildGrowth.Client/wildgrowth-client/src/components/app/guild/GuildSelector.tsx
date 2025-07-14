import SelectInputField from "../../shared/SelectInputField.tsx";
import { useSelector } from "react-redux";
import { RootState } from "../../../core/stores/store.ts";
import RegisterGuildDialog from "../dialogs/RegisterGuildDialog.tsx";
import { Box, MenuItem } from "@mui/material";
import SettingsIcon from '@mui/icons-material/Settings';
import useDialogParent from "../../../core/hooks/common/dialogParentHook.ts";
import useFetchGuilds from "../../../core/hooks/guild/fetchGuildsHook.ts";
import useGuildHandler from "../../../core/stores/handlers/guildHandler.ts";
import GuildDialogRef from "../../../core/models/guild/GuildDialogRef.ts";

const GuildSelector = () => {
  const { dialogRef: registerGuildDialog, handleDialog: handleRegisterGuildDialog } = useDialogParent<GuildDialogRef>();
  const { isLoading, guildId, guildOptions, selectGuild } = useGuildSelector();

  return !isLoading && guildOptions && (
    <>
      <SelectInputField<string>
        value={guildId}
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

  return {
    isLoading,
    guildId,
    guildOptions,
    selectGuild
  };
};

export default GuildSelector;
