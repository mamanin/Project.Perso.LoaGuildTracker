import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import trackerPieSelectorBuilder from '../builders/TrackerPieSelectorBuilder.ts';
import TrackerItemModel from '../models/tracker/TrackerItemModel.ts';

const cols = [
  new TableColumnModel<TrackerItemModel>("ValtanBoss", "Valtan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("VykasBoss", "Vykas", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("KakulBoss", "Kakul", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("BrelshazaBoss", "Brelshaza", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("KayangelBoss", "Kayangel", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss2", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss3", "Akkan", trackerPieSelectorBuilder.build),
];

const adminManagerTableOptions = new TableOptionModel(
  "characterId",
  cols
);

export default adminManagerTableOptions;
