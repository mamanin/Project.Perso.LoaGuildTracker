import ClassModel from '../../models/config/ClassModel.ts';
import SelectOptions from '../../models/common/SelectOptions.ts';

const getClassesOptions = (classes: ClassModel[]) : SelectOptions<string>[] =>
  classes
    .map((c) => ({
      label: c.name,
      value: c.type
    }))
    .sort((a, b) =>
      a.label.localeCompare(b.label));

const getClassDetails = (classes: ClassModel[], className: string) : ClassModel =>
  classes
    .find((c) => c.type === className);

export const configStateUtil = {
  getClassesOptions,
  getClassDetails
}