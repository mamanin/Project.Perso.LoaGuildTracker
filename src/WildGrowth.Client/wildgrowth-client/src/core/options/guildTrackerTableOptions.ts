import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { svgIconBuilder } from '../builders/svgIconBuilder.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';
import { labelBuilder } from '../builders/labelBuilder.ts';
import tableConfig from '../configs/tableConfig.ts';
import { nameof } from "ts-simple-nameof";
import TrackerBodyTableItemModel from "../models/tracker/TrackerBodyTableItemModel.ts";
import { TableConfigModelSatisfier } from "../models/common/TableConfigModel.ts";

export const guildTrackerTableConfig = {
  cell: {
    "label-pseudo": {
      style: {
        cells: {
          ...tableConfig.cell["label-left-fixed"].style.cells,
          ...tableConfig.cell["label-vertical"].style.cells,
          width: "1.75rem",
          border: 'none !important'
        }
      }
    },
    "label-character": {
      style: {
        cells: {
          ...tableConfig.cell["label-left-fixed"].style.cells,
          paddingLeft: "0.5rem",
          left: "1.75rem"
        }
      }
    }
  }
} as const satisfies TableConfigModelSatisfier;

export const startCol: TableColumnModel<TrackerBodyTableItemModel> =
  new TableColumnModel(
    nameof<TrackerBodyTableItemModel>(x => x.pseudo) as keyof TrackerBodyTableItemModel,
    '',
    (cell) =>
      labelBuilder.build<TrackerBodyTableItemModel>(cell, tableConfig.cell["label-vertical"].builder),
    guildTrackerTableConfig.cell["label-pseudo"].style
  );

const cols: TableColumnModel<CharacterTrackerDisplayModel>[] = [
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.name) as keyof CharacterTrackerDisplayModel,
    '',
    (cell) =>
      labelBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell["label-default"].builder),
    guildTrackerTableConfig.cell["label-character"].style
  ),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.icon) as keyof CharacterTrackerDisplayModel,
    '',
    (cell) =>
      svgIconBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell["icon-default"].builder),
    tableConfig.cell["icon-default"].style
  ),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.iLvl) as keyof CharacterTrackerDisplayModel,
    '',
    (cell) =>
      labelBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell["label-fit"].builder),
    tableConfig.cell["label-fit"].style
  )
];

const getGuildTrackerTableOption = (raidsColumns: TableColumnModel<CharacterTrackerDisplayModel>[]) =>
  new TableOptionModel<CharacterTrackerDisplayModel>(
    nameof<CharacterTrackerDisplayModel>(x => x.id) as keyof CharacterTrackerDisplayModel,
    [...cols, ...raidsColumns],
    tableConfig.table["table-default"].style
  );

export default getGuildTrackerTableOption;
