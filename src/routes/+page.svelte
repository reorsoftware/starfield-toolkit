<script>
	import {
		Alert,
		AlertAction,
		AlertDescription,
		AlertTitle
	} from '$lib/components/ui/alert/index.js';
	import { Button } from '$lib/components/ui/button/index.js';
	import ExternalLink from '@lucide/svelte/icons/external-link';
</script>

<div class="prose">
	<h1>Welcome to the RST!</h1>
	<p>
		The RST (Reor Starfield Toolkit) was designed to make crafting easier in <a
			href="https://en.wikipedia.org/wiki/Starfield_(video_game)"
			rel="external">Starfield</a
		>.
	</p>
	<p>
		This toolkit has been built with SvelteKit, and is published as a static application. There are
		no ads, cookies, databases, or servers. Your privacy is maintained.
	</p>
	<p>
		Without the data provided by others online, this project would not have been possible. Please
		check out the <a href="/about">credits</a> page to see where the data is sourced. You'll also
		find a copies of the data I've used in easy to consume
		<span class="font-mono text-primary">.json</span> files.
	</p>
</div>

<Alert class="w-max mt-5" variant="destructive">
	<AlertTitle>MISSING SOME ORGANIC DATA!</AlertTitle>
	<AlertDescription>
		<div>
			This tool is missing a complete list of organic data. Feel free to contribute to increase our accuracy!
			Check out "<span class="font-mono text-primary">o_resources.json</span>" on the <a href="/about">credits</a> page.
		</div>
		<div>
			<Button href="https://github.com/reorsoftware/starfield-toolkit" target="_blank">
				Contribute Organic Data
				<ExternalLink /></Button
			>
		</div>
	</AlertDescription>
</Alert>
<Alert class="w-max mt-5">
	<AlertTitle>MORE DATA REQUIRED!</AlertTitle>
	<AlertDescription>
		<div>
			This toolkit is not complete. If you think you can improve it, or want to submit or correct
			data it uses, please open a PR on GitHub.
		</div>
		<div>
			<Button href="https://github.com/reorsoftware/starfield-toolkit" target="_blank">
				Help out
				<ExternalLink /></Button
			>
		</div>
	</AlertDescription>
</Alert>
