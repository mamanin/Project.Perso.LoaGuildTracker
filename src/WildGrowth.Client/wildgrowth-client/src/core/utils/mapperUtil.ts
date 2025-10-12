import type DictionaryItemModel from '@/core/models/common/DictionaryItemModel.ts';
import type SelectOptionsModel from '@/core/models/common/SelectOptionsModel.ts';

export const ToSelectOptionsModel = (
  dictionary: DictionaryItemModel<string>,
): SelectOptionsModel<string>[] =>
  Object.entries(dictionary).map(([key, value]) => ({
    label: value,
    value: key,
  }));
