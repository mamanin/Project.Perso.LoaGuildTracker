import EntityChip from "../../../shared/EntityChip.tsx";
import { useContext } from "react";
import GuildDetailsModelContext from "../../../../core/contexts/GuildDetailsModelContext.tsx";

const GuildManagement = () => {
  const { guildDetailsModel } = useGuildManagement();
  
  return (
    <>
      <EntityChip
        label={guildDetailsModel.name}
        variant={'h2'}/>
    </>
  );
};

const useGuildManagement = () => {
  const guildDetailsModel = useContext(GuildDetailsModelContext)!;
  
  return {
    guildDetailsModel
  };
}

export default GuildManagement;
