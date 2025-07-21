import RaidModel from "../../../core/models/config/RaidModel.ts";
import TrackerItemModel from "../../../core/models/tracker/TrackerItemModel.ts";
import { Box, Typography } from "@mui/material";
import colorConfig from "../../../core/configs/colorConfig.ts";
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";
import { pickTextColorBasedOnBgColor } from "../../../core/utils/colorUtil.ts";
import { useMemo, useRef } from "react";
import trackerProgressOptions from "../../../core/options/trackerProgressOptions.ts";
import TrackerPieSelectorOptimizer from "./TrackerPieSelector.tsx";
import CharacterTrackerOptionsModel from "../../../core/models/tracker/CharacterTrackerOptionsModel.ts";
import trackerResetProgressOptions from "../../../core/options/trackerResetProgressOptions.ts";

type TrackerLabelProps = {
  options: CharacterTrackerOptionsModel;
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
}

const TrackerChip = (props: TrackerLabelProps) => {
  const selectorRef = useRef<HTMLDivElement | null>(null);
  const { selectorOptions } = useTrackerChip(props.options);

  return (
    <TrackerPieSelectorOptimizer
      {...props}
      selectorRef={selectorRef}
      selectorOptions={selectorOptions}>
      {(isEditing: boolean, trackerItemSetup: TrackerItemModel, options, enableEditingHandler?: () => void) => (
        options && (
          <Box
            ref={selectorRef}
            className={
              'relative whitespace-nowrap px-2 py-[0.03rem] rounded-xl w-full min-w-[5rem] flex justify-center '
              + (props.options.isEditable && !isEditing ? 'clickable ' : '')
              + (!isEditing ? '' : 'max-w-[5rem] ')}
            onClick={
              () => props.options.isEditable && !isEditing && enableEditingHandler
                ? enableEditingHandler()
                : undefined
            }
            sx={{
              outline: isEditing ? `0.065rem solid ${colorConfig.colors.white}` : 'none',
              zIndex: isEditing ? zIndexConfig.pieSelector.button.zIndex : 1,
              backgroundColor: options.color
            }}>
            <Typography
              variant="caption"
              className={'overflow-hidden text-ellipsis'}
              sx={{
                color: pickTextColorBasedOnBgColor(options.color, '#fff', '#000')
              }}>
              {trackerItemSetup.mode ?? ''} {options.label} {trackerItemSetup.gate ? 'G' + trackerItemSetup.gate
              : ''}
            </Typography>
          </Box>
        ))}
    </TrackerPieSelectorOptimizer>
  );
};

const useTrackerChip = (options: CharacterTrackerOptionsModel) => {
  const selectorOptions = useMemo(
    () => ({
      "character-tracker": trackerProgressOptions,
      "character-reset-tracker": trackerResetProgressOptions
    })[options.targetedTracker],
    [options.targetedTracker]
  );

  return {
    selectorOptions
  };
};

export default TrackerChip;
