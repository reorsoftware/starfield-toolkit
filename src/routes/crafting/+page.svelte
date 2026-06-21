<script lang="ts">
	import type { CleanedResource } from '$lib/data/resources';
	import { resources } from '$lib/data/resources';
	import { RarityToColour } from '$lib/data/rarity';
	import { CraftingRecipeMap } from '$lib/data/crafting';
	import { Button } from '$lib/components/ui/button';
	import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '$lib/components/ui/table';
</script>

<Table>
	<TableHeader>
	<TableRow>
		<TableHead>Resource</TableHead>
		<TableHead>Symbol</TableHead>
		<TableHead>Rarity</TableHead>
		<TableHead>Ingredients</TableHead>
		<TableHead>Actions</TableHead>
	</TableRow>
	</TableHeader>
	<TableBody>
	{#each resources as r (r.name)}
		{@render resource(r)}
	{/each}
	</TableBody>
</Table>

{#snippet resource(r: CleanedResource)}
	<TableRow>
		<TableCell>{r.name}</TableCell>
		<TableCell>
			{@render resource_symbol(r)}
		</TableCell>
		<TableCell>{r.rarity}</TableCell>
		<TableCell>
			{@render resource_ingredients(r)}
		</TableCell>
		<TableCell>
			<Button href="/calculator?c={r.name}">Show in calculator</Button>
		</TableCell>
	</TableRow>
{/snippet}

{#snippet resource_symbol(r: CleanedResource)}
	{#if r.type === 'inorganic'}
		{@render render_inorganic_symbol(r)}
	{/if}
	{#if r.type === 'organic'}
		{@render render_organic_symbol(r)}
	{/if}
	{#if r.type === 'manufactured'}
		{@render render_manufactured_symbol(r)}
	{/if}
	{#if r.type === 'NOTLOGGED'}
		{@render render_NOTLOGGED_symbol(r)}
	{/if}
{/snippet}

{#snippet resource_ingredients(r: CleanedResource)}
	{@const recipe = CraftingRecipeMap.get(r)}
	{#if recipe}
		<ul>
			{#each recipe.ingredients as ingredient (ingredient.item)}
				<li>
					{@render resource_symbol(ingredient.item)}
					x{ingredient.count}</li>
			{/each}
		</ul>
	{/if}
{/snippet}

{#snippet render_inorganic_symbol(r: CleanedResource)}
	<span class="text-xs px-1.5 py-0.5 items-center text-white" style="background-color: {r.colour};">
		<span class="text-{RarityToColour(r.rarity)}"> &#9632;</span>
		{r.symbol}
	</span>
{/snippet}

{#snippet render_organic_symbol(r: CleanedResource)}
	<span class="text-xs px-1.5 py-0.5 items-center text-white" style="background-color: mediumseagreen;">
		<span class="text-{RarityToColour(r.rarity)}"> &#9632;</span>
		{r.symbol}
	</span>
{/snippet}

{#snippet render_manufactured_symbol(r: CleanedResource)}
	<span class="text-xs px-1.5 py-0.5 items-center text-white" style="background-color: {r.colour};">
		<span class="text-{RarityToColour(r.rarity)}"> &#9632;</span>
		{r.name}
	</span>
{/snippet}
{#snippet render_NOTLOGGED_symbol(r: CleanedResource)}
	<span class="text-xs px-1.5 py-0.5 items-center text-white" style="background-color: {r.colour};">
		<span class="text-{RarityToColour(r.rarity)}"> &#9632;</span>
		{r.name}
	</span>
{/snippet}



