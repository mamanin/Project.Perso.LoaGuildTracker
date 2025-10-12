import type { Theme } from '@mui/material';
import type { SxProps } from '@mui/system';
import type { LabelBuilderOptionsItem } from '@/core/builders/labelBuilder.ts';
import type { SvgIconBuilderOptionsItem } from '@/core/builders/svgIconBuilder.ts';
import type { TrackerPieSelectorBuilderOptionsItem } from '@/core/builders/trackerPieSelectorBuilder.ts';

export type TableConfigModel = {
  table: {
    [key: string]: TableStyleConfigModel;
  };
  cell: {
    [key: string]: TableCellStyleConfigModel;
  };
};

export type TableStyleConfigModel = {
  style: {
    container: object;
  };
};

export type TableCellStyleConfigModel = {
  builder: Partial<
    LabelBuilderOptionsItem | SvgIconBuilderOptionsItem | TrackerPieSelectorBuilderOptionsItem
  >;
  style: {
    cells: SxProps<Theme>;
    headerCells: SxProps<Theme>;
    bodyCells: SxProps<Theme>;
  };
};

export type TableConfigModelSatisfier = Partial<{
  [key in keyof TableConfigModel]: {
    table: Record<string, TableStyleConfigModelSatisfier>;
    cell: Record<string, TableCellStyleConfigModelSatisfier>;
  }[key];
}>;

export type TableStyleConfigModelSatisfier = Partial<{
  [key in keyof TableStyleConfigModel]: Partial<{
    [element in keyof TableStyleConfigModel[key]]: object;
  }>;
}>;

export type TableCellStyleConfigModelSatisfier = Partial<{
  [key in keyof TableCellStyleConfigModel]: {
    builder: Partial<
      LabelBuilderOptionsItem | SvgIconBuilderOptionsItem | TrackerPieSelectorBuilderOptionsItem
    >;
    style: Partial<{
      [element in keyof TableCellStyleConfigModel[key]]: SxProps<Theme>;
    }>;
  }[key];
}>;
