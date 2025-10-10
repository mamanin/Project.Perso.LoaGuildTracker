import { Box, Typography, type TypographyVariant } from '@mui/material';
import type { ReactElement } from 'react';
import colorConfig from '@/core/configs/colorConfig.ts';

type EntityChipProps = {
	label: string;
	toolTip?: string;
	variant?: TypographyVariant;
	prepends?: ReactElement;
	actions?: ReactElement;
};

const EntityChip = (props: EntityChipProps) => {
	return (
		<Box
			className={'flex flex-row gap-3 w-full default-shadow px-6 py-3 rounded items-center'}
			sx={{ backgroundColor: colorConfig.app.backgroundColor }}
		>
			{props.prepends && props.prepends}

			<Box className={'flex flex-col gap-1 w-full'}>
				{props.toolTip && (
					<Typography color={'red'} variant={'caption'}>
						{props.toolTip}
					</Typography>
				)}

				<Typography className={'w-full overflow-hidden text-ellipsis'} variant={props.variant}>
					{props.label}
				</Typography>
			</Box>

			{props.actions && props.actions}
		</Box>
	);
};

export default EntityChip;
