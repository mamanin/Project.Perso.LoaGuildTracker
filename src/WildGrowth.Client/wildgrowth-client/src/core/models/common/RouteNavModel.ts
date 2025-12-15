import type { ReactNode } from 'react';

type RouteNavModel = {
  state: string;
  label: string;
  icon: ReactNode;
  iconSelected: ReactNode;
};

export default RouteNavModel;
