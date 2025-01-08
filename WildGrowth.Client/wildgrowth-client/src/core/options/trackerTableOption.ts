import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { svgIconBuilder } from '../builders/svgIconBuilder.ts';
import CharacterTrackerDisplayModel from '../models/tracker/CharacterTrackerDisplayModel.ts';
import { labelBuilder } from '../builders/labelBuilder.ts';
import tableConfig from '../configs/tableConfig.ts';
import { nameof } from "ts-simple-nameof";

const cols: TableColumnModel<CharacterTrackerDisplayModel>[] = [
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.name),
    '',
    (ct) => labelBuilder.build<CharacterTrackerDisplayModel>(tableConfig.cell.label.builder, ct),
    {
      ...tableConfig.cell.leftFixed.style
    }),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.icon),
    '',
    (ct) => svgIconBuilder.build<CharacterTrackerDisplayModel>(ct),
    {
      ...tableConfig.cell.icon.style
    }),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.iLvl),
    '',
    (ct) => labelBuilder.build<CharacterTrackerDisplayModel>(tableConfig.cell.label.fit.builder, ct),
    {
      ...tableConfig.cell.label.fit.style
    })
];

const trackerTableOption = (raidsColumns: TableColumnModel<CharacterTrackerDisplayModel>[]) =>
  new TableOptionModel(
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
