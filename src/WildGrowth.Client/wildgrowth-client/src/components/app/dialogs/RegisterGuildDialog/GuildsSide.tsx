import GuildForm from "@/components/app/dialogs/RegisterGuildDialog/GuildForm.tsx";
import GuildManagement from "@/components/app/dialogs/RegisterGuildDialog/GuildManagement.tsx";
import sizeConfig from "@/core/configs/sizeConfig.ts";
import { Box } from "@mui/material";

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
          "create": (<GuildForm/>),
          "update": (<GuildManagement/>)
        })[props.dialogState]
      }
    </Box>
  );
};

export default GuildsSide;
