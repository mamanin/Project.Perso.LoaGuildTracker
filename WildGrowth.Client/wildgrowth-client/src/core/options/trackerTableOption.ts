import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { svgIconBuilder } from '../builders/svgIconBuilder.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';
import { labelBuilder } from '../builders/labelBuilder.ts';
import tableConfig from '../configs/tableConfig.ts';
import { nameof } from "ts-simple-nameof";
import TrackerBodyItem from "../models/tracker/TrackerBodyItem.ts";

export const startCol: TableColumnModel<TrackerBodyItem> =
  new TableColumnModel(
    nameof<TrackerBodyItem>(x => x.pseudo) as keyof TrackerBodyItem,
    '',
    (ct) => labelBuilder.build<TrackerBodyItem>(tableConfig.cell.label.builder, ct),
    {
      ...tableConfig.cell.leftFixed.style
    });

const cols: TableColumnModel<CharacterTrackerDisplayModel>[] = [
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.name) as keyof CharacterTrackerDisplayModel,
    '',
    (ct) => labelBuilder.build<CharacterTrackerDisplayModel>(tableConfig.cell.label.builder, ct),
    {
      ...tableConfig.cell.leftFixed.style
    }),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.icon) as keyof CharacterTrackerDisplayModel,
    '',
    (ct) => svgIconBuilder.build<CharacterTrackerDisplayModel>(ct),
    {
      ...tableConfig.cell.icon.style
    }),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.iLvl) as keyof CharacterTrackerDisplayModel,
    '',
    (ct) => labelBuilder.build<CharacterTrackerDisplayModel>(tableConfig.cell.label.fit.builder, ct),
    {
      ...tableConfig.cell.label.fit.style
    })
];

const trackerTableOption = (raidsColumns: TableColumnModel<CharacterTrackerDisplayModel>[]) =>
  new TableOptionModel<CharacterTrackerDisplayModel>(
    'id',
    [
      ...cols,
      ...raidsColumns
    ],
    {
      ...tableConfig.table.style
    }
  );

export default trackerTableOption;
