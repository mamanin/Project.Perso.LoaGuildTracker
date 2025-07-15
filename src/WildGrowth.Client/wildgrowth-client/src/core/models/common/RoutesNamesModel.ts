type RouteValue = string | RouteSection;

type RouteSection = {
  BASE: string;
  [key: string]: RouteValue;
};

type RoutesNamesModel = {
  [key: string]: RouteValue;
};

export default RoutesNamesModel;

type FeaturesSatisfier<T> = {
  [K in keyof T]: T[K] extends string 
    ? string[]
    : T[K] extends infer U 
      ? FeaturesSatisfier<U>
      : string[]
};

export type RoutesFeaturesSatisfier<T extends RoutesNamesModel = RoutesNamesModel> = FeaturesSatisfier<T>;
