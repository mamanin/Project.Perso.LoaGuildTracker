import { Box } from "@mui/material";
import sizeConfig from "../../../../core/configs/sizeConfig.ts";
import GuildDetailsModel from "../../../../core/models/guild/GuildDetailsModel.ts";
import GuildForm from "./GuildForm.tsx";
import GuildManagement from "./GuildManagement.tsx";

type GuildsSideProps = {
  isNew: boolean;
  selectedGuildDetails: GuildDetailsModel | undefined;
}

const GuildsSide = (props: GuildsSideProps) => {
  return (
    <Box
      className={"hidden-auto-scroll flex-1 flex flex-col gap-4"}
      sx={{
        minWidth: sizeConfig.dialogs.guild.panel.width
      }}>
      {
        props.isNew || props.selectedGuildDetails === undefined ? (
          <GuildForm/>
        ) : (
          <GuildManagement
            selectedGuildDetails={props.selectedGuildDetails}/>
        )
      }
    </Box>
  );
};

export default GuildsSide;
