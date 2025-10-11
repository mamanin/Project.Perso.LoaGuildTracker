import type { Theme } from '@mui/material';
import type { SxProps } from '@mui/system';

type TrackerBodyTableItemModel = {
  pseudo: string;
  order: number;
  style: SxProps<Theme>;
};

export default TrackerBodyTableItemModel;
