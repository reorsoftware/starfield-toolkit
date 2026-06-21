<script>
	import {
		Card,
		CardContent,
		CardDescription,
		CardHeader,
		CardTitle
	} from '$lib/components/ui/card/index.js';
	import { credits } from '$lib/assets/credits';

</script>

<div class="prose">
	<h1>Credits</h1>
</div>

<div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 xl:grid-cols-5 gap-5 mt-5">
	{#each credits as credit (credit.name)}
		<Card class="">
			<CardHeader>
				<CardTitle>{credit.name}</CardTitle>
				<CardDescription>{credit.description}</CardDescription>
			</CardHeader>
			<CardContent>
				<p>
					Thanks to <span class="text-primary break-all">{credit.author}</span>
				</p>
				<p class="mt-5 break-all">
					Data obtained from:<br />
					<a class="text-muted-foreground" href={credit.src} rel="external">{credit.src}</a>
				</p>
			</CardContent>
		</Card>
	{/each}

	<Card class="">
		<CardHeader>
			<CardTitle>Data</CardTitle>
			<CardDescription>Data from the sources listed are converted for easier use</CardDescription>
		</CardHeader>
		<CardContent>
			<p>
				Feel free to use this data in your own projects. Available under the <a
					target="_blank"
					href="/data-licence.txt">MIT</a
				> licence.
			</p>
			<p class="mt-5 break-all">Data available:</p>
			<ul class="list-none">
				<li>
					<a class="text-primary underline" href="/planets.json" target="_blank"
						>planets.json</a
					>
					(<a class="text-primary underline" href="/planets.d.ts" target="_blank"
						>planets.d.ts</a
					>)
				</li>
				<li>
					<a class="text-primary underline" href="/crafting.json" target="_blank"
						>crafting.json</a
					>
				</li>
				<li>
					<a class="text-primary underline" href="/resources.json" target="_blank"
					>resources.json</a
					>
				</li>
			</ul>
		</CardContent>
	</Card>
</div>
