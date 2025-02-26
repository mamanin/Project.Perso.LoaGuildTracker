import EntityShips from "../../../shared/EntityShips.tsx";
import { Box, Button } from "@mui/material";
import colorConfig from "../../../../core/configs/colorConfig.ts";
import GuildDetailsModel from "../../../../core/models/guild/GuildDetailsModel.ts";

type RegisterGuildDialogGuildManagementProps = {
  selectedGuildDetails: GuildDetailsModel;
}

const RegisterGuildDialogGuildManagement = (props: RegisterGuildDialogGuildManagementProps) => {
  return (
    <>
      <EntityShips
        label={props.selectedGuildDetails.name}
        variant={'h2'}/>

      <Box className={"flex-1"} />

      <Button
        variant="outlined"
        className="self-end w-[100px] align-bottom"
        onClick={undefined}
        sx={{
          borderColor: `${colorConfig.colors.red} !important`,
        }}>
        {
          "TODO: leave guild"
        }
      </Button>
    </>
  );
}

export default RegisterGuildDialogGuildManagement;
