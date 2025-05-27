import { LabelBuilderOptionsItem } from "../../builders/labelBuilder.ts";
import { SvgIconBuilderOptionsItem } from "../../builders/svgIconBuilder.ts";
import { TrackerPieSelectorBuilderOptionsItem } from "../../builders/trackerPieSelectorBuilder.ts";

export type TableConfigModel = {
  table: {
    [key: string]: TableStyleConfigModel;
  };
  cell: {
    [key: string]: TableCellStyleConfigModel;
  };
}

export type TableStyleConfigModel = {
  style: {
    container: object;
  };
}

export type TableCellStyleConfigModel = {
  builder: Partial<LabelBuilderOptionsItem | SvgIconBuilderOptionsItem | TrackerPieSelectorBuilderOptionsItem>;
  style: {
    cells: object;
    bodyCells: object;
  };
}

export type TableConfigModelSatisfier = Partial<{
  [K in keyof TableConfigModel]:
  K extends 'table'
    ? Record<string, TableStyleConfigModelSatisfier>
    : K extends 'cell'
      ? Record<string, TableCellStyleConfigModelSatisfier>
      : never;
}>;

export type TableStyleConfigModelSatisfier = Partial<{
  [K in keyof TableStyleConfigModel]: Partial<{
    [E in keyof TableStyleConfigModel[K]]: object;
  }>;
}>;

export type TableCellStyleConfigModelSatisfier = Partial<{
  [K in keyof TableCellStyleConfigModel]:
  K extends 'builder'
    ? Partial<LabelBuilderOptionsItem | SvgIconBuilderOptionsItem | TrackerPieSelectorBuilderOptionsItem>
    : K extends 'style'
      ? Partial<{
        [E in keyof TableCellStyleConfigModel[K]]: object
      }>
      : never;
}>;
