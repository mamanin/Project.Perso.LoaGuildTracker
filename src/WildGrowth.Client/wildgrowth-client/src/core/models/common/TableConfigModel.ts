import { LabelBuilderOptionsItem } from "../../builders/labelBuilder.ts";
import { SvgIconBuilderOptionsItem } from "../../builders/svgIconBuilder.ts";
import { TrackerPieSelectorBuilderOptionsItem } from "../../builders/trackerPieSelectorBuilder.ts";
import { SxProps } from "@mui/system";
import { Theme } from "@mui/material";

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
    cells: SxProps<Theme>;
    headerCells: SxProps<Theme>;
    bodyCells: SxProps<Theme>;
  };
}

export type TableConfigModelSatisfier = Partial<{
  [K in keyof TableConfigModel]: ({
    'table': Record<string, TableStyleConfigModelSatisfier>
    'cell': Record<string, TableCellStyleConfigModelSatisfier>
  })[K]
}>;

export type TableStyleConfigModelSatisfier = Partial<{
  [K in keyof TableStyleConfigModel]: Partial<{
    [E in keyof TableStyleConfigModel[K]]: object;
  }>;
}>;

export type TableCellStyleConfigModelSatisfier = Partial<{
  [K in keyof TableCellStyleConfigModel]: ({
    'builder': Partial<LabelBuilderOptionsItem | SvgIconBuilderOptionsItem | TrackerPieSelectorBuilderOptionsItem>
    'style': Partial<{
      [E in keyof TableCellStyleConfigModel[K]]: SxProps<Theme>
    }>
  })[K]
}>;
