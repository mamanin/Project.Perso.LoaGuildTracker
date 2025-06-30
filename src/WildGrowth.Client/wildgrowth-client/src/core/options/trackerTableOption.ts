import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { svgIconBuilder } from '../builders/svgIconBuilder.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';
import { labelBuilder } from '../builders/labelBuilder.ts';
import tableConfig from '../configs/tableConfig.ts';
import { nameof } from "ts-simple-nameof";
import TrackerBodyItemModel from "../models/tracker/TrackerBodyItemModel.ts";
import { TableConfigModelSatisfier } from "../models/common/TableConfigModel.ts";
import sizeConfig from "../configs/sizeConfig.ts";

const trackerTableConfig = {
  cell: {
    pseudo: {
      style: {
        cells: {
          ...tableConfig.cell.leftFixed.style.cells,
          ...tableConfig.cell.verticalLabel.style.cells,
          maxWidth: `${sizeConfig.tables.tracker.cells.pseudo.width} !important`,
          width: `${sizeConfig.tables.tracker.cells.pseudo.width} !important`,
          border: 'none !important'
        }
      }
    },
    character: {
      style: {
        cells: {
          ...tableConfig.cell.leftFixed.style.cells,
          left: `calc(${sizeConfig.tables.tracker.cells.pseudo.width} - 1.7px) !important`
        }
      }
    },
    tracker: {
      style: {
        bodyCells: {
          minWidth: '7rem',
          maxWidth: '7rem'
        }
      }
    }
  }
} as const satisfies TableConfigModelSatisfier;

export default trackerTableConfig;

export const startCol: TableColumnModel<TrackerBodyItemModel> =
  new TableColumnModel(
    nameof<TrackerBodyItemModel>(x => x.pseudo) as keyof TrackerBodyItemModel,
    '',
    (cell) =>
      labelBuilder.build<TrackerBodyItemModel>(cell, tableConfig.cell.verticalLabel.builder),
    trackerTableConfig.cell.pseudo.style);

const cols: TableColumnModel<CharacterTrackerDisplayModel>[] = [
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.name) as keyof CharacterTrackerDisplayModel,
    '',
    (cell) =>
      labelBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell.label.builder),
    trackerTableConfig.cell.character.style),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.icon) as keyof CharacterTrackerDisplayModel,
    '',
    (cell) =>
      svgIconBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell.icon.builder),
    tableConfig.cell.icon.style),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.iLvl) as keyof CharacterTrackerDisplayModel,
    '',
    (cell) =>
      labelBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell.fitLabel.builder),
    tableConfig.cell.fitLabel.style)
];

export const trackerTableOption = (raidsColumns: TableColumnModel<CharacterTrackerDisplayModel>[]) =>
  new TableOptionModel<CharacterTrackerDisplayModel>(
    nameof<CharacterTrackerDisplayModel>(x => x.id) as keyof CharacterTrackerDisplayModel,
    [...cols, ...raidsColumns],
    tableConfig.table.common.style
  );
