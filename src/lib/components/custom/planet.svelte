<script lang="ts">
	import {
		Card,
		CardContent,
		CardDescription,
		CardHeader,
		CardTitle
	} from '$lib/components/ui/card';
	import Orbit from '@lucide/svelte/icons/orbit';

	import type {BodyData} from '../../../resources/output/body_data'
	import { type PlanetInfo, resources } from '../../../routes/planets/data';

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

	const { planet } = $props();
</script>

{@render renderPlanet(planet)}

{#snippet renderPlanet(item: BodyData)}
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
