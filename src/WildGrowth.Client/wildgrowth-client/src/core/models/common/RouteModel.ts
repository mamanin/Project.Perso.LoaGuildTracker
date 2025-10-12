import type { ReactNode } from 'react';

export type RouteModel = {
  element: ReactNode;
  state: string;
  index?: boolean;
  path?: string;
  isHidden?: boolean;
  sidebarProps?: {
    displayText: string;
    icon?: ReactNode;
    iconSelected?: ReactNode;
  };
};
