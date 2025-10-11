type RouteConfigModel = {
  path: string;
  features?: string[];
};

type RouteConfigModelSatisfier = {
  base: RouteConfigModel;
  [key: string]: RouteConfigModel;
};

export default RouteConfigModelSatisfier;
