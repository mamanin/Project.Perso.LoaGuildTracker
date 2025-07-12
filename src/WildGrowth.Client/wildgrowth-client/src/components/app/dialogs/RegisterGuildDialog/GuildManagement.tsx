import EntityChip from "../../../shared/EntityChip.tsx";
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
    </>
  );
};

export default GuildManagement;
