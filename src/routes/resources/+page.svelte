<script lang="ts">
	import type { CleanedResource } from '$lib/data/resources';
	import { resources } from '$lib/data/resources';
	import { RarityToColour } from '$lib/data/rarity';
</script>

<table>
	<thead>
		<tr>
			<th>Resource</th>
			<th>Symbol</th>
			<th>Rarity</th>
			<th>Mass</th>
			<th>Value</th>
		</tr>
	</thead>
	<tbody>
		{#each resources as r (r.name)}
			{@render resource(r)}
		{/each}
	</tbody>
</table>

{#snippet resource(r: CleanedResource)}
	<tr>
		<td>{r.name}</td>
		<td>
			{@render resource_symbol(r)}
		</td>
		<td>{r.rarity}</td>
		<td>{r.mass}</td>
		<td>{r.value}</td>
	</tr>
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
{/snippet}

{#snippet render_inorganic_symbol(r: CleanedResource)}
	<span class="text-xs px-1.5 py-0.5 items-center text-white" style="background-color: {r.colour};">
		<span class="text-{RarityToColour(r.rarity)}"> &#9632;</span>
		{r.symbol}
	</span>
{/snippet}

{#snippet render_organic_symbol(r: CleanedResource)}
	<span class="text-xs px-1.5 py-0.5 items-center text-white" style="background-color: {r.colour};">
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


