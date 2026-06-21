<script lang="ts">
	import cytoscape from 'cytoscape';
	import dagre from 'cytoscape-dagre';
	import { onMount } from 'svelte';
	import { Alert } from '$lib/components/ui/alert';
	import { AlertDescription, AlertTitle } from '$lib/components/ui/alert/index.js';
	import AlertCircleIcon from '@lucide/svelte/icons/alert-circle';
	import {
		type CraftingRecipe,
		CraftingRecipeFinder,
		type CraftingRecipeTree,
		CraftingRecipeTreeBuilder
	} from '$lib/data/crafting';

	import { page } from '$app/state';

	import planetData from '../../resources/output/body_data.json';
	import type { BodyData } from '../../resources/output/body_data';

	import Planet from '$lib/components/custom/planet.svelte';
	import {
		Card,
		CardContent,
		CardDescription,
		CardHeader,
		CardTitle
	} from '$lib/components/ui/card/index.js';

	cytoscape.use(dagre);
	let cy: cytoscape.Core;

	let target = $state<string | null>('');
	const targetRecipe = $derived(CraftingRecipeFinder(target));
	const tree = $derived(targetRecipe ? CraftingRecipeTreeBuilder(targetRecipe) : undefined);

	const planetInorganicSets: { planet: BodyData; inorganics: Set<string> }[] = planetData.map(
		(planet) => {
			return {
				planet: planet,
				inorganics: new Set(planet.inorganics)
			};
		}
	);

	const allTreeInorganics = $derived(
		tree === undefined
			? new Set()
			: new Set(tree.nodes.filter((a) => a.type === 'inorganic').map((a) => a.symbol))
	);

	const planetsWithAllInorganics = $derived(
		planetInorganicSets.filter((b) => {
			return b.inorganics.isSupersetOf(allTreeInorganics);
		})
	);

	// console.log({ planetInorganicSets });
	// console.log({ allTreeInorganics });
	// console.log({ planetsWithAllInorganics });

	function TreeToCy(tree: CraftingRecipeTree | undefined): cytoscape.ElementDefinition[] {
		if (tree === undefined) {
			return [
				{
					data: { id: 'no recipe' }
				}
			];
		}

		return [
			...tree.nodes.map((node) => {
				return {
					data: {
						id: node.name,
						rarity: node.rarity,
						type: node.type,
						colour: node.colour,
						symbol: node.symbol
					}
				};
			}),
			...tree.edges.map((edge) => {
				return {
					data: {
						id: `${edge.source.name}-${edge.target.name}`,
						source: edge.source.name,
						target: edge.target.name,
						count: edge.count
					}
				};
			})
		];
	}

	onMount(() => {
		target = page.url.searchParams.get('c');
		cy = cytoscape({
			container: document.getElementById('cy'), // container to render in
			userPanningEnabled: true,
			userZoomingEnabled: true,
			zoomingEnabled: true,
			panningEnabled: true,
			zoom: 0.5,
			minZoom: 0.5,
			maxZoom: 1,
			elements: TreeToCy(tree),
			style: [
				// the stylesheet for the graph
				{
					selector: 'node',
					style: {
						'background-color': 'data(colour)',
						label: 'data(id)'
					}
				},
				{
					selector: '[count]',
					style: {
						width: 3,
						'line-color': '#eee',
						'target-arrow-color': '#ccc',
						'target-arrow-shape': 'triangle',
						'curve-style': 'bezier',
						label: (ele) => {
							return 'x' + ele.data('count');
						}
					}
				},
				{
					selector: "[type = 'inorganic']",
					style: {
						label: 'data(symbol)',
						shape: 'rectangle',
						'text-valign': 'center',
						color: 'white'
					}
				},
				{
					selector: '[rarity]',
					style: {
						'outline-style': 'solid',
						'outline-width': 3
					}
				},
				{
					selector: "[rarity = 'common']",
					style: {
						'outline-color': 'grey'
					}
				},
				{
					selector: "[rarity = 'uncommon']",
					style: {
						'outline-color': 'blue'
					}
				},
				{
					selector: "[rarity = 'rare']",
					style: {
						'outline-color': 'darkorchid'
					}
				},
				{
					selector: "[rarity = 'exotic']",
					style: {
						'outline-color': 'darkgoldenrod'
					}
				},
				{
					selector: "[rarity = 'unique']",
					style: {
						'outline-color': 'aquamarine'
					}
				},
				{
					selector: "[type = 'manufactured']",
					style: {
						shape: 'hexagon'
					}
				},
				{
					selector: "[type = 'organic']",
					style: {
						shape: 'triangle'
					}
				},
				{
					selector: "[type = 'NOTLOGGED']",
					style: {
						'background-color': 'grey',
						shape: 'star'
					}
				}
			],

			layout: { name: 'dagre', rankDir: 'LR', minLen: (e) => 3 }
		});
	});
</script>

<h1>Graph</h1>
<div id="cy" style="height: 500px" class="border-2"></div>

{#if target === null}
	<Alert class="w-max mx-auto mt-5">
		<AlertCircleIcon></AlertCircleIcon>
		<AlertTitle>Select a recipe first!</AlertTitle>
		<AlertDescription>
			Head to <a href="/crafting" class="text-primary underline">crafting</a> to select a recipe to view.
		</AlertDescription>
	</Alert>
{:else if targetRecipe === undefined}
	<Alert class="w-max mx-auto mt-5" variant="destructive">
		<AlertCircleIcon></AlertCircleIcon>
		<AlertTitle>Recipe not found!</AlertTitle>
		<AlertDescription>
			Head to <a href="/crafting" class="text-primary underline">crafting</a> to select a recipe to view.
		</AlertDescription>
	</Alert>
{:else}
	<Alert class="w-max mx-auto mt-5">
		<AlertCircleIcon></AlertCircleIcon>
		<AlertTitle
			>You have selected <span class="text-primary">
				{targetRecipe.product.name}
			</span></AlertTitle
		>
		<AlertDescription>Look at the graphic above to see how it's made.</AlertDescription>
	</Alert>
{/if}

<div class="mt-5">
	<h1>Planets with all required inorganic resources:</h1>
	{#if planetsWithAllInorganics.length === 0}
		<p>None :(</p>
	{:else if planetsWithAllInorganics.length > 0 && planetsWithAllInorganics.length <= 7}
		<div class="grid gap-5 grid-cols-1 sm:grid-cols-2 lg:grid-cols-4">
			{#each planetsWithAllInorganics as planet (planet.planet.key)}
				<Planet planet={planet.planet} />
			{/each}
		</div>
	{:else}
		{@const limitedList = planetsWithAllInorganics.slice(0, 7)}
		<div class="grid gap-5 grid-cols-1 sm:grid-cols-2 lg:grid-cols-4">
			{#each limitedList as planet (planet.planet.key)}
				<Planet planet={planet.planet} />
			{/each}
			<Card>
				<CardHeader>
					<CardTitle>MORE PLANETS</CardTitle>
					<CardDescription
						>There are {planetsWithAllInorganics.length - 7} more planets with these resources!</CardDescription
					>
				</CardHeader>
				<CardContent
					>Go to <a href="/planets" class="text-primary underline">planets</a> and use the filter
					<code
						class="bg-muted relative rounded px-[0.3rem] py-[0.2rem] font-mono text-sm font-semibold"
						>{[...allTreeInorganics].join(' ')}</code
					> to find them</CardContent
				>
			</Card>
		</div>
	{/if}
</div>

<!--<table>-->
<!--	<tbody>-->
<!--	{#each crafting as craft (`${craft.item}`)}-->
<!--		<tr>-->
<!--			<td>{craft.item}</td>-->
<!--			<td>{craft.power}</td>-->
<!--			<td>{craft.category}</td>-->
<!--			<td>-->
<!--				<ul>-->
<!--					{#each craft.resources as res (res.symbol)}-->
<!--						<li>{res.item} ({res.symbol}) x{res.count}</li>-->
<!--					{/each}-->
<!--				</ul>-->
<!--			</td>-->
<!--			<td>-->
<!--				<ul>-->
<!--					{#each craft.components as res (res.item)}-->
<!--						<li>{res.item} x{res.count}</li>-->
<!--					{/each}-->
<!--				</ul>-->
<!--			</td>-->
<!--			<td>-->
<!--				<Button onclick={() => setItem(craft)}>Select</Button>-->
<!--&lt;!&ndash;				<button class="btn" onclick={} title="select {craft.item}">Select</button>&ndash;&gt;-->
<!--			</td>-->
<!--		</tr>-->
<!--	{/each}-->
<!--	</tbody>-->
<!--</table>-->
