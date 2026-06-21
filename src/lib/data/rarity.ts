export type Rarity = 'common' | 'uncommon' | 'rare' | 'exotic' | 'unique';

export function RarityToNumber(rarity: Rarity): number {
	switch (rarity) {
		case 'common':
			return 1;
		case 'uncommon':
			return 2;
		case 'rare':
			return 3;
		case 'exotic':
			return 4;
		case 'unique':
			return 5;
	}
}

export function NumberToRarity(value: number): Rarity {
	if (value == 2) return 'uncommon';
	if (value == 3) return 'rare';
	if (value == 4) return 'exotic';
	if (value == 5) return 'unique';
	return 'common';
}

export function StringToRarity(value: string): Rarity {
	if (value === 'uncommon') return 'uncommon';
	if (value === 'rare') return 'rare';
	if (value === 'exotic') return 'exotic';
	if (value === 'unique') return 'unique';
	return 'common';
}

export function RarityToColour(rarity: Rarity): string {
	if (rarity === 'common') return 'gray-500';
	if (rarity === 'uncommon') return 'blue-500';
	if (rarity === 'rare') return 'purple-500';
	if (rarity === 'exotic') return 'yellow-500';
	if (rarity === 'unique') return 'emerald-500';
	return 'gray-500';
}