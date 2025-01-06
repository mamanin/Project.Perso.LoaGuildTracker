import DictionaryItemModel from "../models/common/DictionaryItemModel.ts";
import SelectOptionsModel from "../models/common/SelectOptionsModel.ts";

export const ToSelectOptionsModel = (dictionary: DictionaryItemModel<string>): SelectOptionsModel<string>[] =>
  Object.entries(dictionary).map(([key, value]) => ({
    value: key,
    label: value,
  }));
