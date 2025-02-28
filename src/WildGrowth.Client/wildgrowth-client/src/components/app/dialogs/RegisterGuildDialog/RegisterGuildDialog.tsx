import { ForwardedRef, forwardRef, useEffect, useState } from 'react';
import { Box } from '@mui/material';
import BaseDialog from "../../../shared/BaseDialog.tsx";
import sizeConfig from "../../../../core/configs/sizeConfig.ts";
import GuildOptionsModel from "../../../../core/models/guild/GuildOptionsModel.ts";
import GuildDetailsModel from "../../../../core/models/guild/GuildDetailsModel.ts";
import useDialog from "../../../../core/hooks/common/dialogHook.ts";
import RegisterGuildDialogCharactersSide from "./RegisterGuildDialog.CharactersSide.tsx";
import RegisterGuildDialogGuildsSide from "./RegisterGuildDialog.GuildsSide.tsx";
import GuildDialogRef from "../../../../core/models/common/GuildDialogRef.ts";

type RegisterGuildDialogProps = {
  isNew?: boolean;
  selectedGuild?: GuildOptionsModel;
  setSelectedGuild: (guild: GuildOptionsModel) => void;
}

const RegisterGuildDialog = forwardRef((props: RegisterGuildDialogProps, ref: ForwardedRef<GuildDialogRef | undefined>) => {
  const { isOpen, setIsOpen } = useDialog(ref);
  const { selectedGuildDetails } = useGuildsDialog(isOpen, props.selectedGuild);

  return (
    <BaseDialog
      state={isOpen}
      stateAction={setIsOpen}
      width={sizeConfig.dialogs.guild.width}
      height={sizeConfig.dialogs.guild.height}
      hideTitle
      hideActions>
        <Box className={"h-full flex flex-wrap gap-x-8 gap-y-4 overflow-hidden"}>
          <RegisterGuildDialogGuildsSide
            isNew={props.isNew ?? false}
            selectedGuildDetails={selectedGuildDetails}/>
  
          <RegisterGuildDialogCharactersSide
            isNew={props.isNew ?? false}
            selectedGuildDetails={selectedGuildDetails}/>
        </Box>
    </BaseDialog>
  );
});

const useGuildsDialog = (isOpen: boolean, selectedGuild?: GuildOptionsModel) => {
  const [selectedGuildDetails, setSelectedGuildDetails] = useState<GuildDetailsModel | undefined>(undefined);

  useEffect(() => {
    if (!isOpen)
      return;
    
    setSelectedGuildDetails(selectedGuild ? {
      id: selectedGuild.value,
      name: selectedGuild.label
    } : undefined)

    return () => setSelectedGuildDetails(undefined);
  }, [isOpen, selectedGuild]);

  return {
    selectedGuildDetails
  }
}

export default RegisterGuildDialog;
