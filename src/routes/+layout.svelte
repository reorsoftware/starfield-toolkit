<script lang="ts">
	import './layout.css';
	import favicon from '$lib/assets/favicon.svg';
	import {
		NavigationMenuItem,
		NavigationMenuLink,
		NavigationMenuList,
		NavigationMenuRoot
	} from '$lib/components/ui/navigation-menu';

	let { children } = $props();

	const routes = [
		{
			title: 'Home',
			route: '/'
		},
		{
			title: 'Calculator',
			route: '/calculator'
		},
		{
			title: 'Planets',
			route: '/planets'
		},
		{
			title: 'Crafting',
			route: '/crafting'
		},
		{
			title: 'Resources',
			route: '/resources'
		},
		{
			title: 'Data',
			route: '/data'
		},
		{
			title: 'Credits',
			route: '/about'
		},

	]
</script>

<svelte:head><link rel="icon" href={favicon} /></svelte:head>
<div class="container mx-auto px-2">
	<NavigationMenuRoot class="mb-5">
		<NavigationMenuList class="flex-wrap">
			{#each routes as route (route.route)}
				<NavigationMenuItem>
					<NavigationMenuLink href={route.route} class="text-primary">{route.title}</NavigationMenuLink>
				</NavigationMenuItem>
			{/each}
		</NavigationMenuList>
	</NavigationMenuRoot>

	{@render children()}
</div>
