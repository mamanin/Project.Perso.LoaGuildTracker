type RoutesNamesModel = {
  APP: {
    BASE: string;
    TRACKER: string;
    ROSTER: string;
  };
  AUTH: {
    BASE: string;
    LOGIN: string;
    REGISTER: string;
  };
};

export default RoutesNamesModel;

export type RoutesSatisfier = {
  [BR in keyof RoutesNamesModel]: Partial<{
    [Key in keyof RoutesNamesModel[BR]]: string[];
  }>;
};
