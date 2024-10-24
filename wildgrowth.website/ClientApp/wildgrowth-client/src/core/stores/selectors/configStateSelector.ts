import SelectOptions from '../../models/common/SelectOptions.ts';
import ClassModel from '../../models/config/ClassModel.ts';
import { createSelector } from '@reduxjs/toolkit';

const getClassDetails = createSelector(
  [(state: { classes: ClassModel[], className: string }) => state],
  ({ classes, className }) : ClassModel | undefined =>
    classes
      .find(c => c.type === className));

const getClassesOptions = createSelector(
  [(state: { classes: ClassModel[] }) => state],
  ({ classes }) : SelectOptions<string>[] =>
    classes
      .map((c) => ({
        label: c.name,
        value: c.type
      }))
      .sort((a, b) =>
        a.label.localeCompare(b.label))
);

export const configStateSelector = {
  getClassDetails,
  getClassesOptions
}