// import craftingList from "../../resources/output/crafting_outpost.json"
// import organicResources from "$lib/data/raw/o_resources.json"
// import inorganicResources from "$lib/data/raw/i_resources.json"
// import type { ResourceData } from '../../resources/output/resource';
//
// interface Craftable {
// 	item: string;
// 	power: string;
// 	category: string;
// }
//
// interface CraftableUnmapped extends Craftable {
// 	resources: { item: string, count: string }[];
// 	components: { item: string, count: string }[];
// }
//
// interface CraftableMapped extends Craftable {
// 	resources: { item: string, symbol: string, count: number }[];
// 	components: { item: string, count: number }[];
// }
//
// const resources: ResourceData[] = [...inorganicResources, ...organicResources];
// const resourceMap : Map<string, ResourceData> = new Map(resources.map((r) => [r.name, r]));
// const components = [];
//
// const craftingTyped: CraftableUnmapped[] = craftingList as CraftableUnmapped[];
// const craftingMapped: CraftableMapped[] = craftingTyped.map((c) => {
// 	return {
// 		item: c.item,
// 		power: c.power,
// 		category: c.category,
// 		resources: c.resources.map((r) => ({
// 			item: r.item,
// 			symbol: resourceMap.get(r.item)?.symbol ?? r.item,
// 			count: Number(r.count)
// 		})),
// 		components: c.components.map((comp) => ({
// 			item: comp.item,
// 			count: Number(comp.count)
// 		})),
// 	}
// });
//
// export const crafting = craftingMapped;
// export type craftingType = CraftableMapped;