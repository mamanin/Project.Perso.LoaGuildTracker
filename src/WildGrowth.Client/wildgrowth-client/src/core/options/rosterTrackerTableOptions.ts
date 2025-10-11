// noinspection DuplicatedCode: specific configuration
import { nameof } from 'ts-simple-nameof';
import { labelBuilder } from '@/core/builders/labelBuilder.ts';
import { svgIconBuilder } from '@/core/builders/svgIconBuilder.ts';
import tableConfig from '@/core/configs/tableConfig.ts';
import TableColumnModel from '@/core/models/common/table/TableColumnModel.ts';
import TableOptionModel from '@/core/models/common/table/TableOptionModel.ts';
import type CharacterTrackerDisplayModel from '@/core/models/tracker/CharacterTrackerDisplayModel.ts';

const cols: TableColumnModel<CharacterTrackerDisplayModel>[] = [
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.name) as keyof CharacterTrackerDisplayModel,
    '',
    cell =>
      labelBuilder.build<CharacterTrackerDisplayModel>(
        cell,
        tableConfig.cell['label-default'].builder,
      ),
    tableConfig.cell['label-left-fixed'].style,
  ),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.icon) as keyof CharacterTrackerDisplayModel,
    '',
    cell =>
      svgIconBuilder.build<CharacterTrackerDisplayModel>(
        cell,
        tableConfig.cell['icon-default'].builder,
      ),
    tableConfig.cell['icon-default'].style,
  ),
  new TableColumnModel(
    nameof<CharacterTrackerDisplayModel>(x => x.iLvl) as keyof CharacterTrackerDisplayModel,
    '',
    cell =>
      labelBuilder.build<CharacterTrackerDisplayModel>(cell, tableConfig.cell['label-fit'].builder),
    tableConfig.cell['label-fit'].style,
  ),
];

const getRosterTrackerTableOption = (
  raidsColumns: TableColumnModel<CharacterTrackerDisplayModel>[],
) =>
  new TableOptionModel<CharacterTrackerDisplayModel>(
    nameof<CharacterTrackerDisplayModel>(x => x.id) as keyof CharacterTrackerDisplayModel,
    [
      ...cols,
      ...raidsColumns,
    ],
    tableConfig.table['table-default'].style,
  );

export default getRosterTrackerTableOption;
