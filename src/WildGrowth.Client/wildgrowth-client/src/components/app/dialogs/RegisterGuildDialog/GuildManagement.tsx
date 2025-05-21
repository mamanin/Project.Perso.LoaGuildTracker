import EntityChip from "../../../shared/EntityChip.tsx";
import { Box, Button } from "@mui/material";
import colorConfig from "../../../../core/configs/colorConfig.ts";
import GuildDetailsModel from "../../../../core/models/guild/GuildDetailsModel.ts";

type GuildManagementProps = {
  selectedGuildDetails: GuildDetailsModel;
}

const GuildManagement = (props: GuildManagementProps) => {
  return (
    <>
      <EntityChip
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

export default GuildManagement;
