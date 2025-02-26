import { Box } from "@mui/material";
import sizeConfig from "../../../../core/configs/sizeConfig.ts";
import GuildDetailsModel from "../../../../core/models/guild/GuildDetailsModel.ts";
import RegisterGuildDialogGuildForm from "./RegisterGuildDialog.GuildForm.tsx";
import RegisterGuildDialogGuildManagement from "./RegisterGuildDialog.GuildManagement.tsx";
import { useEffect } from "react";

type RegisterGuildDialogGuildsSideProps = {
  isNew: boolean;
  selectedGuildDetails: GuildDetailsModel | undefined;
}

const RegisterGuildDialogGuildsSide = (props: RegisterGuildDialogGuildsSideProps) => {

  useEffect(() => {
    console.log(props.selectedGuildDetails);
  }, [props.selectedGuildDetails]);

  useEffect(() => {
    console.log(props.isNew);
  }, [props.isNew]);
  
  return (
    <Box
      className={"hidden-auto-scroll flex-1 flex flex-col gap-4"}
      sx={{
        minWidth: sizeConfig.dialogs.guild.panel.width
      }}>
      {
        props.isNew || props.selectedGuildDetails === undefined ? (
          <RegisterGuildDialogGuildForm/>
        ) : (
          <RegisterGuildDialogGuildManagement
            selectedGuildDetails={props.selectedGuildDetails}/>
        )
      }
    </Box>
  )
}

export default RegisterGuildDialogGuildsSide;
