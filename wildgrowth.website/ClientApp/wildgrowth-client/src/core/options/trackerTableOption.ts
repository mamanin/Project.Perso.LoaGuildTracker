import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { IconBuilderItem, svgIconBuilder } from '../builders/svgIconBuilder.ts';
import CharacterTrackerModel from '../models/tracker/CharacterTrackerModel.ts';
import { labelBuilder, LabelBuilderItem } from '../builders/labelBuilder.ts';

const cols : TableColumnModel<CharacterTrackerModel>[] = [
  new TableColumnModel(
    'name', '', (ct) => labelBuilder.build(ct as LabelBuilderItem), { isFixed: true }),
  new TableColumnModel(
    'classIcon', '', (ct) => svgIconBuilder.build(ct as IconBuilderItem), { isFixed: true }),
  new TableColumnModel(
    'iLvl', '', (ct) => labelBuilder.build(ct as LabelBuilderItem), { isFixed: true })
];

const trackerTableOption = (bossesColumns: TableColumnModel<CharacterTrackerModel>[]) =>
  new TableOptionModel(
    'id',
    [
      ...cols,
      ...bossesColumns
    ]
  );


export default trackerTableOption;
