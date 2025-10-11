import { Box, Typography } from '@mui/material';
import { useRef } from 'react';
import TrackerPieSelectorOptimizer from '@/components/app/tracker/TrackerPieSelector.tsx';
import colorConfig from '@/core/configs/colorConfig.ts';
import zIndexConfig from '@/core/configs/zIndexConfig.ts';
import type RaidModel from '@/core/models/config/RaidModel.ts';
import type CharacterTrackerOptionsModel from '@/core/models/tracker/CharacterTrackerOptionsModel.ts';
import type TrackerItemModel from '@/core/models/tracker/TrackerItemModel.ts';
import trackerProgressOptions from '@/core/options/trackerProgressOptions.ts';
import trackerResetProgressOptions from '@/core/options/trackerResetProgressOptions.ts';
import { pickTextColorBasedOnBgColor } from '@/core/utils/colorUtil.ts';

type TrackerLabelProps = {
  options: CharacterTrackerOptionsModel;
  raidDetails: RaidModel;
  trackerItem: TrackerItemModel;
  saveChanges: (value: TrackerItemModel) => void;
};

const TrackerChip = (props: TrackerLabelProps) => {
  const selectorRef = useRef<HTMLDivElement | null>(null);
  const { selectorOptions } = useTrackerChip(props.options);

  return (
    <TrackerPieSelectorOptimizer
      {...props}
      selectorOptions={selectorOptions}
      selectorRef={selectorRef}>
      {(isEditing, trackerItem, progressOptions, enableEditingHandler) =>
        progressOptions && (
          <Box
            className={
              'relative flex w-full min-w-[5rem] justify-center whitespace-nowrap rounded-xl px-2 py-[0.03rem]'
              + (props.options.isEditable && !isEditing ? 'clickable' : '')
              + (!isEditing ? '' : 'max-w-[5rem]')
            }
            onClick={() =>
              props.options.isEditable && !isEditing && enableEditingHandler
                ? enableEditingHandler()
                : undefined
            }
            ref={selectorRef}
            sx={{
              backgroundColor: progressOptions.color,
              outline: isEditing ? `0.065rem solid ${colorConfig.colors.white}` : 'none',
              zIndex: isEditing ? zIndexConfig.pieSelector.button.zIndex : 1,
            }}>
            <Typography
              className={'overflow-hidden text-ellipsis'}
              sx={{ color: pickTextColorBasedOnBgColor(progressOptions.color, '#fff', '#000') }}
              variant='caption'>
              {trackerItem.mode ?? ''} {progressOptions.label}{' '}
              {trackerItem.gate ? `G${trackerItem.gate}` : ''}
            </Typography>
          </Box>
        )
      }
    </TrackerPieSelectorOptimizer>
  );
};

const useTrackerChip = (options: CharacterTrackerOptionsModel) => {
  const selectorOptions = {
    'character-reset-tracker': trackerResetProgressOptions,
    'character-tracker': trackerProgressOptions,
  }[options.targetedTracker];

  return { selectorOptions };
};

export default TrackerChip;
