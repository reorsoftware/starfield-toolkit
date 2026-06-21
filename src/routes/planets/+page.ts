import planetData from "../../resources/output/body_data.json"
import inorganicResources from "$lib/data/raw/i_resources.json"
import type { BodyData } from '../../resources/output/body_data';
import type { ResourceData } from '../../resources/output/resource';
import type { PageLoad } from '../../../.svelte-kit/types/src/routes/planets/$types';

export const prerender = true;

export const load: PageLoad = () => {
	return { planets: planetData as BodyData[] }
}