import {ForwardedRef, forwardRef, useEffect, useState} from 'react';
import { Box } from '@mui/material';
import BaseDialog from "../../shared/BaseDialog.tsx";
import sizeConfig from "../../../core/configs/sizeConfig.ts";
import GuildDetailsModel from "../../../core/models/guild/GuildDetailsModel.ts";
import useDialog from "../../../core/hooks/common/dialogHook.ts";
import CharactersSide from "./RegisterGuildDialog/CharactersSide.tsx";
import GuildsSide from "./RegisterGuildDialog/GuildsSide.tsx";
import GuildDialogRef from "../../../core/models/guild/GuildDialogRef.ts";
import GuildDetailsModelContext from "../../../core/contexts/GuildDetailsModelContext.tsx";
import GuildOptionsModel from "../../../core/models/guild/GuildOptionsModel.ts";
import useGuildHandler from "../../../core/stores/handlers/guildHandler.ts";

const RegisterGuildDialog = forwardRef((_, ref: ForwardedRef<GuildDialogRef | undefined>) => {
  const { isOpen, setIsOpen } = useDialog(ref);
  const { dialogState, selectedGuildDetails } = useGuildsDialog(isOpen);
  
  return (
    <BaseDialog
      state={isOpen}
      stateAction={setIsOpen}
      width={sizeConfig.dialogs.guild.width}
      height={sizeConfig.dialogs.guild.height}
      hideTitle
      hideActions>
      <GuildDetailsModelContext value={selectedGuildDetails}>
        {
          isOpen && (
            <Box className={"h-full flex flex-wrap gap-x-8 gap-y-4 overflow-hidden"}>
              <GuildsSide
                dialogState={dialogState}/>

              {
                selectedGuildDetails && (
                  <CharactersSide
                    dialogState={dialogState}/>
                )
              }
            </Box>
          )
        }
      </GuildDetailsModelContext>
    </BaseDialog>
  );
});

const useGuildsDialog = (isOpen: boolean) => {
  const { currentGuild } = useGuildHandler();
  
  const [dialogState, setDialogState] = useState<"create" | "update">("create");
  const [selectedGuild, setSelectedGuild] = useState<GuildOptionsModel | undefined>(undefined);
  const [selectedGuildDetails, setSelectedGuildDetails] = useState<GuildDetailsModel | undefined>(undefined);

  useEffect(() => {
    console.log(currentGuild)
    console.log(currentGuild)
    console.log(currentGuild)
    setSelectedGuild(currentGuild);
  }, [currentGuild]);

  useEffect(() => {
    setDialogState(selectedGuild ? "update" : "create");
  }, [selectedGuild]);

  useEffect(() => {
    if (!isOpen)
      return;

    setSelectedGuildDetails(selectedGuild
      ? {
        id: selectedGuild.value, 
        name: selectedGuild.label
      } 
      : undefined
    );
  }, [isOpen, selectedGuild]);

  return {
    dialogState,
    selectedGuildDetails
  };
};

export default RegisterGuildDialog;
