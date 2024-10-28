import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import { trackerPieSelectorBuilder } from '../builders/trackerPieSelectorBuilder.ts';
import CharacterTrackerModel from '../models/tracker/CharacterTrackerModel.ts';

const cols = [
  new TableColumnModel<CharacterTrackerModel>('RosterCharacter', '', trackerPieSelectorBuilder.build),
  new TableColumnModel<CharacterTrackerModel>('ValtanBoss', 'Valtan', trackerPieSelectorBuilder.build),
  new TableColumnModel<CharacterTrackerModel>('VykasBoss', 'Vykas', trackerPieSelectorBuilder.build),
  new TableColumnModel<CharacterTrackerModel>('KakulBoss', 'Kakul', trackerPieSelectorBuilder.build),
  new TableColumnModel<CharacterTrackerModel>('BrelshazaBoss', 'Brelshaza', trackerPieSelectorBuilder.build),
  new TableColumnModel<CharacterTrackerModel>('KayangelBoss', 'Kayangel', trackerPieSelectorBuilder.build),
  new TableColumnModel<CharacterTrackerModel>('AkkanBoss', 'Akkan', trackerPieSelectorBuilder.build)
];

const adminManagerTableOptions = new TableOptionModel(
  'id',
  cols
);

export default adminManagerTableOptions;
