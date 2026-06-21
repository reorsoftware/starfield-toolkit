export interface CraftableData {
	item: string,
	ingredients: { item: string, count: number }[],
	machine: string
}