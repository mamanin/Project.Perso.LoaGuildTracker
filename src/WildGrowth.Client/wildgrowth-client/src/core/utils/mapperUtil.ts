import DictionaryItemModel from "@/core/models/common/DictionaryItemModel.ts";
import SelectOptionsModel from "@/core/models/common/SelectOptionsModel.ts";

export const ToSelectOptionsModel = (dictionary: DictionaryItemModel<string>): SelectOptionsModel<string>[] =>
  Object.entries(dictionary).map(([key, value]) => ({
    value: key,
    label: value
  }));
