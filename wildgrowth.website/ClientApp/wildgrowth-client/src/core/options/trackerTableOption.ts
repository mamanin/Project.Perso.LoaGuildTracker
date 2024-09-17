import TableColumnModel from '../models/common/TableColumnModel.ts';
import TableOptionModel from '../models/common/TableOptionModel.ts';
import pieSelectorBuilder from '../builders/PieSelectorBuilder.ts';
import TrackerItemModel from '../models/tracker/TrackerItemModel.ts';

const cols = [
  new TableColumnModel<TrackerItemModel>("ValtanBoss", "Valtan", pieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("VykasBoss", "Vykas", pieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("KakulBoss", "Kakul", pieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("BrelshazaBoss", "Brelshaza", pieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("KayangelBoss", "Kayangel", pieSelectorBuilder.build),
  new TableColumnModel<TrackerItemModel>("AkkanBoss", "Akkan", pieSelectorBuilder.build)
];

const adminManagerTableOptions = new TableOptionModel(
  "employee_number",
  cols
);

export default adminManagerTableOptions;
