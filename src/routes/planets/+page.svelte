<script lang="ts">
	import { onMount } from 'svelte';
	import {
		Card,
		CardContent,
		CardDescription,
		CardHeader,
		CardTitle
	} from '$lib/components/ui/card';
	import Orbit from '@lucide/svelte/icons/orbit';

	import { resources, planets, type PlanetInfo } from './data';

	const planetCache: PlanetCacheInfo[] = planets.map((p) => {
		return {
			...p,
			symbolSet: new Set([
				...p.inorganics.map((o) => o.toLowerCase()),
				...p.organics.map((o) => o.toLowerCase())
			])
		};
	});

	interface PlanetCacheInfo extends PlanetInfo {
		symbolSet: Set<string>;
	}

	function levelToColour(level: number) {
		if (level >= 70) return 'bg-violet-500';
		if (level >= 60) return 'bg-fuchsia-500';
		if (level >= 50) return 'bg-red-500';
		if (level >= 40) return 'bg-orange-500';
		if (level >= 30) return 'bg-amber-500';
		if (level >= 20) return 'bg-yellow-500';
		if (level >= 10) return 'bg-lime-500';
		return 'bg-green-500';
	}

	function resToColour(res: string) {
		const lowerRes = res.toLowerCase();
		const info = resources.find((r) => r.symbol.toLowerCase() === lowerRes);

		if (info) {
			return info.colour;
		}
		return '#999';
	}

	function resToBorder(res: string) {
		const lowerRes = res.toLowerCase();
		const info = resources.find((r) => r.symbol.toLowerCase() === lowerRes);

		if (info) {
			if (info.rarity === 'common') return 'text-gray-500';
			if (info.rarity === 'uncommon') return 'text-blue-500';
			if (info.rarity === 'rare') return 'text-purple-500';
			if (info.rarity === 'exotic') return 'text-yellow-500';
			if (info.rarity === 'unique') return 'text-emerald-500';
		}
		return 'text-gray-500';
	}

	function filterPlanets(planets: PlanetInfo[], filter: string): PlanetInfo[] {
		if (filter.trim() === '') return planets;

		const filterParts = filter.trim().split(' ').map((part) => part.trim().toLowerCase());
		const filterSet = new Set(filterParts);

		return planetCache.filter((planet) => {
			// const planetSet = new Set([
			// 	...planet.organics.map((o) => o.toLowerCase()),
			// 	...planet.inorganics.map((o) => o.toLowerCase())
			// ]);

			//console.log({ filterSet, planetSet})

			return filterSet.isSubsetOf(planet.symbolSet);
		});
	}

	let loading = $state(true);
	let search = $state('');

	let items: PlanetInfo[] = $derived(filterPlanets(planets, search));

	onMount(() => {
		loading = false;
	});

	export const render_planet = renderPlanet;
</script>

<div class="prose">
	<h1>Planets</h1>
	<input type="text" bind:value={search} placeholder="Enter 1+ resource symbols..." />
</div>

<div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-6 gap-5 mt-5">
	{#if loading}
		Loading...
	{:else}
		{#each items as planet (planet.key)}
			{@render renderPlanet(planet)}
		{/each}
	{/if}
</div>

{#snippet renderPlanet(item: PlanetInfo)}
	<Card>
		<CardHeader>
			<CardTitle>
				<div class="flex justify-between items-center">
					<div>
						{item.planetName}
						{#if item.planetNameAlternative}
							<span class="text-xs text-muted-foreground">
								({item.planetNameAlternative})
							</span>
						{/if}
					</div>
					{@render renderLevel(item.level)}
				</div>
			</CardTitle>
			<CardDescription>
				<Orbit size={12} class="inline" />
				{item.starSystem}
			</CardDescription>
		</CardHeader>
		<CardContent>
			{@render renderResources(item)}
		</CardContent>
	</Card>
{/snippet}

{#snippet renderLevel(level: number)}
	<div class="text-xs px-1.5 py-0.5 flex items-center text-white {levelToColour(level)}">
		{level}
	</div>
{/snippet}

{#snippet renderResources(item: PlanetInfo)}
	<div class="flex flex-wrap gap-1">
		{#each item.inorganics as res (res)}
			{@render renderResource(res)}
		{/each}
		{#each item.organics as res (res)}
			{@render renderResource(res)}
		{/each}
	</div>
{/snippet}

{#snippet renderResource(res: string)}
	<span
		class="text-xs px-1.5 py-0.5 items-center text-white"
		style="background-color: {resToColour(res)};"
	>
		<span class={resToBorder(res)}> &#9632;</span>
		{res}
	</span>
{/snippet}
