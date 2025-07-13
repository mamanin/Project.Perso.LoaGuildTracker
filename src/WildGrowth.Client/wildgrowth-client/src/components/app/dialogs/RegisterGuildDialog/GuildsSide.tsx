import { Box } from "@mui/material";
import sizeConfig from "../../../../core/configs/sizeConfig.ts";
import GuildForm from "./GuildForm.tsx";
import GuildManagement from "./GuildManagement.tsx";

type GuildsSideProps = {
  dialogState: "create" | "update";
}

const GuildsSide = (props: GuildsSideProps) => {
  return (
    <Box
      className={"hidden-auto-scroll flex-1 flex flex-col gap-4"}
      sx={{
        minWidth: sizeConfig.dialogs.guild.panel.width
      }}>
      {
        ({
          "create": (<GuildForm />),
          "update": (<GuildManagement />)
        })[props.dialogState]
      }
    </Box>
  );
};

export default GuildsSide;
