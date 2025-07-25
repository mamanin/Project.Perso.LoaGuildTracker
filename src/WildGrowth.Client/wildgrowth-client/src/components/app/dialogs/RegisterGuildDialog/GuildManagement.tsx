import EntityChip from "../../../shared/EntityChip.tsx";
import { useContext } from "react";
import GuildDetailsModelContext from "../../contexts/GuildDetailsModelContext.tsx";

const GuildManagement = () => {
  const guildDetailsContext = useContext(GuildDetailsModelContext);

  return guildDetailsContext && (
    <>
      <EntityChip
        label={guildDetailsContext.name}
        variant={'h2'}/>
    </>
  );
};

export default GuildManagement;
