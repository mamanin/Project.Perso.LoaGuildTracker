import GuildDetailsModelContext from "@/components/app/contexts/GuildDetailsModelContext.tsx";
import EntityChip from "@/components/shared/EntityChip.tsx";
import { useContext } from "react";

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
