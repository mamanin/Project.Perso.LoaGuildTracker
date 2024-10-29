import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { IconBuilderItem, svgIconBuilder } from '../builders/svgIconBuilder.ts';
import CharacterTrackerModel from '../models/tracker/CharacterTrackerModel.ts';
import { labelBuilder, LabelBuilderItem } from '../builders/labelBuilder.ts';
import tableConfig from '../configs/tableConfig.ts';

const cols : TableColumnModel<CharacterTrackerModel>[] = [
  new TableColumnModel(
    'name',
    '',
    (ct) => labelBuilder.build(tableConfig.cell.label.builder, ct as LabelBuilderItem),
    {
      ...tableConfig.cell.leftFixed.style
    }),
  new TableColumnModel(
    'classIcon',
    '',
    (ct) => svgIconBuilder.build(ct as IconBuilderItem),
    {
      ...tableConfig.cell.icon.style
    }),
  new TableColumnModel(
    'iLvl',
    '',
    (ct) => labelBuilder.build(tableConfig.cell.label.fit.builder, ct as LabelBuilderItem),
    {
      ...tableConfig.cell.label.fit.style
    }),
];

const trackerTableOption = (bossesColumns: TableColumnModel<CharacterTrackerModel>[]) =>
  new TableOptionModel(
    'id',
    [
      ...cols,
      ...bossesColumns
    ],
    {
      ...tableConfig.table.style
    }
  );


export default trackerTableOption;
