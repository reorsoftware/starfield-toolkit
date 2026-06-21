import type { CleanedResource } from '$lib/data/resources';
import manufactured_resources from './raw/m_resources.json';
import type { RawResourceManufactured } from '$lib/data/raw/m_resources';
import { resources } from './resources';

export type CraftingIngredient = {
	item: CleanedResource;
	count: number;
};

export type CraftingRecipe = {
	product: CleanedResource;
	quantity: number;
	ingredients: CraftingIngredient[];
};

const manufactured_resources_typed = manufactured_resources as RawResourceManufactured[];

const manufactured_resources_recipes: CraftingRecipe[] = manufactured_resources_typed.map(
	(manufactured: RawResourceManufactured) => {
		return {
			product: resources.find((r) => r.name === manufactured.item),
			quantity: 1,
			ingredients: extract_ingredients(manufactured)
		} as CraftingRecipe;
	}
);

function extract_ingredients(m: RawResourceManufactured): CraftingIngredient[] {
	const ingredients = [];
	if (m.material1) ingredients.push({ item: find_resource(m.material1), count: m.material1_count });
	if (m.material2) ingredients.push({ item: find_resource(m.material2), count: m.material2_count });
	if (m.material3) ingredients.push({ item: find_resource(m.material3), count: m.material3_count });
	if (m.material4) ingredients.push({ item: find_resource(m.material4), count: m.material4_count });
	return ingredients;
}

function find_resource(name: string): CleanedResource {
	return (
		resources.find((r) => r.name.toLowerCase() === name.toLowerCase()) ?? {
			name: name,
			type: 'NOTLOGGED',
			symbol: null,
			rarity: 'common',
			mass: 0,
			value: 0,
			colour: '#ff0000',
			icon: null
		}
	);
}

export const CraftingRecipes = [...manufactured_resources_recipes];
export const CraftingRecipeMap = new Map<CleanedResource, CraftingRecipe>(
	CraftingRecipes.map((r) => [r.product, r])
);

export function CraftingRecipeFinder(item: string | null): CraftingRecipe | undefined {
	if (item === null) return undefined;
	if (item === undefined) return undefined;
	return CraftingRecipeMap.get(find_resource(item));
}

export type CraftingRecipeTree = {
	nodes: CleanedResource[];
	edges: { source: CleanedResource; target: CleanedResource, count: number }[];
	root: CleanedResource;
};

export function CraftingRecipeTreeBuilder(recipe: CraftingRecipe): CraftingRecipeTree {
	const tree: CraftingRecipeTree = { nodes: [], edges: [], root: recipe.product };
	const nodes = new Set<CleanedResource>();
	const edges = new Set<{ source: CleanedResource; target: CleanedResource, count: number }>();
	const queue = [recipe.product];

	while (queue.length > 0) {
		const current = queue.shift();
		if (current === undefined) continue;

		nodes.add(current);

		const currentRecipe = CraftingRecipeMap.get(current);
		if (currentRecipe === undefined) continue;

		for (const i of currentRecipe.ingredients) {
			if (!nodes.has(i.item)) {
				queue.push(i.item);
			}
			edges.add({ target: current, source: i.item, count: i.count });
		}
	}

	tree.nodes = [...nodes];
	tree.edges = [...edges];
	return tree;
}
