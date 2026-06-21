import raw_resources_manufactured from '$lib/data/raw/m_resources.json';
import raw_resources_organic from '$lib/data/raw/o_resources.json';
import raw_resources_inorganic from '$lib/data/raw/i_resources.json';

import type { RawResourceManufactured } from '$lib/data/raw/m_resources';
import type { RawResourceOrganic } from '$lib/data/raw/o_resources';
import type { RawResourceInorganic } from '$lib/data/raw/i_resources';

import type { Rarity } from './rarity';
import { NumberToRarity, StringToRarity } from './rarity';

interface CleanedResource {
	name: string;
	type: 'organic' | 'inorganic' | 'manufactured' | 'NOTLOGGED';
	symbol: string | null;
	rarity: Rarity;
	mass: number;
	value: number;
	colour: string;
	icon: string | null;
}

const raw_resources_manufactured_typed = raw_resources_manufactured as RawResourceManufactured[];
const raw_resources_inorganic_typed = raw_resources_inorganic as RawResourceInorganic[];
const raw_resources_organic_typed = raw_resources_organic as RawResourceOrganic[];

const cleaned_resources_manufactured: CleanedResource[] = raw_resources_manufactured_typed.map(
	(manufactured: RawResourceManufactured) => {
		return {
			name: manufactured.item,
			type: 'manufactured',
			symbol: null,
			rarity: NumberToRarity(manufactured.rarity),
			mass: 0,
			value: 0,
			colour: '#333333',
			icon: null
		} as CleanedResource;

	}
);

const cleaned_resources_organic: CleanedResource[] = raw_resources_organic_typed.map(
	(organic: RawResourceOrganic) => {
		return {
			name: organic.name,
			type: 'organic',
			symbol: organic.symbol,
			rarity: StringToRarity(organic.rarity),
			mass: organic.mass,
			value: organic.value,
			colour: organic.colour,
			icon: organic.icon ?? null
		} as CleanedResource;
	}
)

const cleaned_resources_inorganic: CleanedResource[] = raw_resources_inorganic_typed.map(
	(organic: RawResourceInorganic) => {
		return {
			name: organic.name,
			type: 'inorganic',
			symbol: organic.symbol,
			rarity: StringToRarity(organic.rarity),
			mass: organic.mass,
			value: organic.value,
			colour: organic.colour,
			icon: null
		} as CleanedResource;
	}
)

export const resources = [...cleaned_resources_manufactured, ...cleaned_resources_organic, ...cleaned_resources_inorganic];

export type { CleanedResource };
