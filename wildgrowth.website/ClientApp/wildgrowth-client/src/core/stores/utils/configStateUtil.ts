import { store } from '../store.ts';
import ClassesModel from '../../models/config/ClassesModel.ts';
import SelectOptions from '../../models/common/SelectOptions.ts';

const getClassesOptions = () : SelectOptions<string>[] =>
  store.getState().configState.classes
    .map((c) => ({
      label: c.name,
      value: c.type
    }))
    .sort((a, b) =>
      a.label.localeCompare(b.label, undefined, { sensitivity: 'base'}));

const getClassDetails = (className: string) : ClassesModel =>
  store.getState().configState.classes.find((c) => c.type === className);

export const configStateUtil = {
  getClassesOptions,
  getClassDetails
}