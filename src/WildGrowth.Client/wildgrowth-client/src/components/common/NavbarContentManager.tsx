import GuildSelector from '@/components/app/guild/GuildSelector.tsx';
import useRouteFeature from '@/core/hooks/common/routeFeatureHook.ts';

const NavbarContentManager = () => {
  const { hasFeature } = useRouteFeature();

  if (hasFeature('navbar:guild-selector')) return <GuildSelector />;

  return undefined;
};

export default NavbarContentManager;
