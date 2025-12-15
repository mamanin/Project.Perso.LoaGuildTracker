import { Outlet } from 'react-router';
import usePageView from '@/core/hooks/common/pageViewHook.ts';

const GlobalLayout = () => {
  usePageView();

  return <Outlet />;
};

export default GlobalLayout;
