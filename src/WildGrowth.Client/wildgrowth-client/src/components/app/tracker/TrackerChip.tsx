import RaidModel from "../../../core/models/config/RaidModel.ts";
import TrackerItemModel from "../../../core/models/tracker/TrackerItemModel.ts";
import { Box, Typography } from "@mui/material";
import colorConfig from "../../../core/configs/colorConfig.ts";
import zIndexConfig from "../../../core/configs/zIndexConfig.ts";
import { pickTextColorBasedOnBgColor } from "../../../core/utils/colorUtil.ts";
import { useEffect, useRef, useState } from "react";
import ProgressOptionModel from "../../../core/models/tracker/ProgressOptionModel.ts";
import progressOptions from "../../../core/options/progressOptions.ts";
import TrackerPieSelectorOptimizer from "./TrackerPieSelector.tsx";

type TrackerLabelProps = {
  isEditable: boolean;
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
}

const TrackerChip = (props: TrackerLabelProps) => {
  const { pieLabelRef, trackerItemSetup, setTrackerItemSetup, advancementOption } = useTrackerChip(props.trackerItem);

  return trackerItemSetup && advancementOption && (
    <TrackerPieSelectorOptimizer
      {...props}
      pieLabelRef={pieLabelRef}
      trackerItemSetup={trackerItemSetup}
      setTrackerItemSetup={setTrackerItemSetup}
      advancementOption={advancementOption}>
      {(isEditing: boolean, enableEditingHandler?: () => void) => (
        <Box
          ref={pieLabelRef}
          className={
            'relative whitespace-nowrap px-2 py-[0.03rem] rounded-xl w-full min-w-[5rem] flex justify-center '
            + (props.isEditable && !isEditing ? 'clickable ' : '')
            + (!isEditing ? '' : 'max-w-[5rem] ')}
          onClick={() => props.isEditable && !isEditing && enableEditingHandler ? enableEditingHandler() : undefined}
          sx={{
            outline: isEditing ? `0.065rem solid ${colorConfig.colors.white}` : 'none',
            zIndex: isEditing ? zIndexConfig.pieSelector.button.zIndex : 1,
            backgroundColor: advancementOption.color
          }}>
          <Typography
            variant="caption"
            className={'overflow-hidden text-ellipsis'}
            sx={{
              color: pickTextColorBasedOnBgColor(advancementOption.color, '#fff', '#000')
            }}>
            {trackerItemSetup.mode ?? ''} {advancementOption.label} {trackerItemSetup.gate ? 'G' + trackerItemSetup.gate
            : ''}
          </Typography>
        </Box>
      )}
    </TrackerPieSelectorOptimizer>
  );
};

const useTrackerChip = (trackerItem: TrackerItemModel) => {
  const pieLabelRef = useRef<HTMLDivElement | null>(null);

  const [trackerItemSetup, setTrackerItemSetup] = useState<TrackerItemModel>(trackerItem);
  const [advancementOption, setAdvancementOption] = useState<ProgressOptionModel | undefined>(undefined);

  useEffect(
    () => setTrackerItemSetup(trackerItem),
    [trackerItem]
  );

  useEffect(
    () => setAdvancementOption(progressOptions.find(
      (item) => item.value === trackerItemSetup.progress)
    ), [trackerItemSetup]
  );

  return {
    pieLabelRef,
    trackerItemSetup,
    setTrackerItemSetup,
    advancementOption
  };
};

export default TrackerChip;
