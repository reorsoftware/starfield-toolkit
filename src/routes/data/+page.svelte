<script lang="ts">
	import { onMount } from 'svelte';

	onMount(extract);

	function extract() {
		let table = document.getElementById('data-table') as HTMLTableElement;

		let rows = Array.from(table.rows).slice(2);

		let items = rows.map((row) => {
			return {
				item: row.cells[1].innerText,
				resources: cell_extract(row.cells[2]),
				components: cell_extract(row.cells[3]),
				power: row.cells[4].innerText,
				category: row.cells[0].innerText,
			}
		})

		$inspect(items)
	}

	function cell_extract(cell: HTMLTableCellElement) {
		return Array.from(cell.children).map((child) => {
			return {
				item: (child.firstChild as HTMLDivElement).innerText,
				count: (child.lastChild as HTMLDivElement).innerText,
			}
		});
	}
</script>

<table id="data-table">
	<thead id="data-table-header"
		><tr
			><td colspan="12"
				>Data has been pulled from various online sources. Please contact me with any corrections.</td
			></tr
		><tr><th>Category</th><th>Name</th><th>Resources</th><th>Components</th><th>Power</th></tr
		></thead
	><tbody id="data-table-body"
		><tr
			><td>Power</td><td>Solar Array</td><td
				><div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power">6</td></tr
		><tr
			><td>Power</td><td>Solar Dome</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Tau Grade Rheostat</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">12</td></tr
		><tr
			><td>Power</td><td>Wind Turbine</td><td
				><div class="table-rescom-container">
					<div>Cobalt</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Nickel</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div></td
			><td></td><td class="table-cell-power">6</td></tr
		><tr
			><td>Power</td><td>Wind Turbine - Advanced</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Isocentered Magnet</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">14</td></tr
		><tr
			><td>Power</td><td>Fueled Generator</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Isocentered Magnet</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Austenitic Manifold</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Tau Grade Rheostat</div>
					<div>1</div>
				</div></td
			><td class="table-cell-power">20</td></tr
		><tr
			><td>Power</td><td>Reactor</td><td
				><div class="table-rescom-container">
					<div>Lead</div>
					<div>10</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Tau Grade Rheostat</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Paramagnon Conductor</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Nuclear Fuel Rod</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Supercooled Magnet</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Control Rod</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">30</td></tr
		><tr
			><td>Power</td><td>Reactor - Advanced</td><td
				><div class="table-rescom-container">
					<div>Lead</div>
					<div>20</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Tasine Superconductor</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Vytinium Fuel Rod</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>10</div>
				</div>
				<div class="table-rescom-container">
					<div>Power Circuit</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Rothicite Magnet</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Control Rod</div>
					<div>5</div>
				</div></td
			><td class="table-cell-power">100</td></tr
		><tr
			><td>Power</td><td>Powered Switch</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Power</td><td>Industrial Light</td><td
				><div class="table-rescom-container">
					<div>Xenon</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Power</td><td>Light Post</td><td
				><div class="table-rescom-container">
					<div>Xenon</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Power</td><td>Industrial Wall Light</td><td
				><div class="table-rescom-container">
					<div>Argon</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Extractors</td><td>Extractor - Solid</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Tungsten</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power">-5</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Solid - Commercial</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Isotopic Coolant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Drilling Rig</div>
					<div>1</div>
				</div></td
			><td class="table-cell-power">-10</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Solid - Industrial</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Isotopic Coolant</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Aldumite Drilling Rig</div>
					<div>1</div>
				</div></td
			><td class="table-cell-power">-20</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Liquid</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Nickel</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power">-5</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Liquid - Commercial</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Molecular Sieve</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Austenitic Manifold</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-10</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Liquid - Industrial</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Substrate Molecule Sieve</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Veryl-Treated Manifold</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-20</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Gas</td><td
				><div class="table-rescom-container">
					<div>Copper</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Nickel</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power">-5</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Gas - Commercial</td><td
				><div class="table-rescom-container">
					<div>Vanadium</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Molecular Sieve</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Reactive Gauge</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-10</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Gas - Industrial</td><td
				><div class="table-rescom-container">
					<div>Vanadium</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Substrate Molecule Sieve</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Reactive Gauge</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-20</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Atmospheric</td><td
				><div class="table-rescom-container">
					<div>Benzene</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Membrane</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power">-5</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Atmospheric - Commercial</td><td
				><div class="table-rescom-container">
					<div>Tantalum</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Semimetal Wafer</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Austenitic Manifold</div>
					<div>1</div>
				</div></td
			><td class="table-cell-power">-5</td></tr
		><tr
			><td>Extractors</td><td>Extractor - Atmospheric - Industrial</td><td
				><div class="table-rescom-container">
					<div>Tantalum</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Indicite Wafer</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Austenitic Manifold</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-5</td></tr
		><tr
			><td>Storage</td><td>Transfer Container</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Tungsten</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Lubricant</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Solid</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Solid - Medium</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>10</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Solid - Large</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>20</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>16</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>10</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Liquid</td><td
				><div class="table-rescom-container">
					<div>Nickel</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Liquid - Medium</td><td
				><div class="table-rescom-container">
					<div>Nickel</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>10</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Liquid - Large</td><td
				><div class="table-rescom-container">
					<div>Nickel</div>
					<div>16</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>20</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>10</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Gas</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Gas - Medium</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>10</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Storage - Gas - Large</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>16</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>20</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>10</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Warehouse - Small</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Titanium</div>
					<div>5</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Warehouse - Medium</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>10</div>
				</div>
				<div class="table-rescom-container">
					<div>Titanium</div>
					<div>8</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Storage</td><td>Warehouse - Large</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>20</div>
				</div>
				<div class="table-rescom-container">
					<div>Titanium</div>
					<div>16</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>10</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Builders</td><td>Simple Fabricator</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-5</td></tr
		><tr
			><td>Builders</td><td>Compound Fabricator</td><td
				><div class="table-rescom-container">
					<div>Tungsten</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Isotopic Coolant</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-8</td></tr
		><tr
			><td>Builders</td><td>Multiplex Fabricator</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Polymer</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Lubricant</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Positron Battery</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-12</td></tr
		><tr
			><td>Builders</td><td>Animal Husbandry Facility</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Reactive Gauge</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Builders</td><td>Animal Husbandry Facility - Commercial</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>12</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>7</div>
				</div>
				<div class="table-rescom-container">
					<div>Molecular Sieve</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Builders</td><td>Animal Husbandry Facility - Industrial</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>16</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>9</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>9</div>
				</div>
				<div class="table-rescom-container">
					<div>Substrate Molecule Sieve</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Builders</td><td>Greenhouse</td><td
				><div class="table-rescom-container">
					<div>Fluorine</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Reactive Gauge</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Builders</td><td>Greenhouse - Commercial</td><td
				><div class="table-rescom-container">
					<div>Fluorine</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>7</div>
				</div>
				<div class="table-rescom-container">
					<div>Molecular Sieve</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Builders</td><td>Greenhouse - Industrial</td><td
				><div class="table-rescom-container">
					<div>Fluorine</div>
					<div>12</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>9</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>9</div>
				</div>
				<div class="table-rescom-container">
					<div>Substrate Molecule Sieve</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Structures</td><td>Outpost Airlock</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Four Wall Hab</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Four Wall Hab - Double</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>10</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>6</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hydroponic Hab A</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hydroponic Hab B</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Science Hab Small</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Science Hab Flat Small</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Military Hab</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Titanium</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hab Round</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>6</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hydroponic Hab Round</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>6</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Small Hex Hab</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>6</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Large Hex Hab</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>10</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hallway - Industrial</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hallway - Military</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hallway - Science</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Hallway - Hydroponic</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Structures</td><td>Watchtower</td><td
				><div class="table-rescom-container">
					<div>Argon</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>10</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>16</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>12</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Crafting</td><td>Industrial Workbench</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Crafting</td><td>Cooking Station</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Alkanes</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Crafting</td><td>Pharmaceutical Lab</td><td
				><div class="table-rescom-container">
					<div>Chlorine</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Benzene</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Crafting</td><td>Weapon Workbench</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Nickel</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Sealant</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Crafting</td><td>Spacesuit Workbench</td><td
				><div class="table-rescom-container">
					<div>Cosmetic</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Fiber</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Crafting</td><td>Research Lab</td><td
				><div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Defense</td><td>Ballistic Turret Mk I</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Lead</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power">-3</td></tr
		><tr
			><td>Defense</td><td>Ballistic Turret Mk II</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Tungsten</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-4</td></tr
		><tr
			><td>Defense</td><td>Ballistic Turret Mk III</td><td
				><div class="table-rescom-container">
					<div>Lubricant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Titanium</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Tungsten</div>
					<div>5</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Microsecond Regulator</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>4</div>
				</div></td
			><td class="table-cell-power">-5</td></tr
		><tr
			><td>Defense</td><td>Laser Turret Mk I</td><td
				><div class="table-rescom-container">
					<div>Chlorine</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Fluorine</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power">-3</td></tr
		><tr
			><td>Defense</td><td>Laser Turret Mk II</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Iridium</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Tau Grade Rheostat</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Paramagnon Conductor</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-5</td></tr
		><tr
			><td>Defense</td><td>Laser Turret Mk III</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Xenon</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Isotopic Coolant</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Tasine Superconductor</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-8</td></tr
		><tr
			><td>Defense</td><td>Tick Turret Mk I</td><td
				><div class="table-rescom-container">
					<div>Chlorine</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Fluorine</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power">-3</td></tr
		><tr
			><td>Robots</td><td>Sanitation Mini Bot</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Garden Mini Bot</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Security Mini Bot</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>3</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Engineering Robot</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Uranium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Polymer</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Positron Battery</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Logistics Robot</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Uranium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Polymer</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Positron Battery</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Power Management Robot</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Uranium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Polymer</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Positron Battery</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Security Robot 01</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Uranium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Polymer</div>
					<div>4</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Positron Battery</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Paramagnon Conductor</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Robots</td><td>Security Robot 02</td><td
				><div class="table-rescom-container">
					<div>Titanium</div>
					<div>6</div>
				</div>
				<div class="table-rescom-container">
					<div>Plutonium</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Polymer</div>
					<div>5</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Microsecond Regulator</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Paramagnon Conductor</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Chair</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Chair</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Couch</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Bench</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Bench</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Stool</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Stool</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Bed</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Bunk Bed</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>3</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Cot</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Sleeping Bag</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Futon</td><td
				><div class="table-rescom-container">
					<div>Sealant</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Table</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Medical Table</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Coffee Table</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Table</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Bar Table</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Side Table</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Wooden Desk</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Desk</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Office Desk Partition</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Cabinet</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Industrial Cabinet</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Wall Cabinet</td><td
				><div class="table-rescom-container">
					<div>Nickel</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Shelf</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Supply Shelf</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Wall Shelf</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Furniture</td><td>Refrigerator</td><td
				><div class="table-rescom-container">
					<div>Fluorine</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Storage Box</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Storage Crate</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>4</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Flood Lamp - Handheld</td><td
				><div class="table-rescom-container">
					<div>Argon</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Picture</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Pigment</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Poster</td><td
				><div class="table-rescom-container">
					<div>Ornamental</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Warning Sign</td><td
				><div class="table-rescom-container">
					<div>Ornamental</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Dart Board</td><td
				><div class="table-rescom-container">
					<div>Ornamental</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Rug</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Ornamental</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Floor Mat</td><td
				><div class="table-rescom-container">
					<div>Polymer</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Utility Cart</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Hand Cart</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Storage Bin</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>White Board - Floor</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Diagnostic Machine</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Desk Monitor</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Coffee Maker 16 1</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Portable Stove Top</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Alkanes</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Sink</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Toilet</td><td
				><div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Toilet Paper</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Towel Rack</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Potted Plant</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Decorations</td><td>Hanging Plant</td><td
				><div class="table-rescom-container">
					<div>Fiber</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Mannequin</td><td
				><div class="table-rescom-container">
					<div>Polymer</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Pigment</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Data Slate Display</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Adhesive</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Display Case</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Helmet Display</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Weapon Rack</td><td
				><div class="table-rescom-container">
					<div>Copper</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Weapon Case</td><td
				><div class="table-rescom-container">
					<div>Polymer</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Titanium</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Displays</td><td>Backpack Stand</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Structural Material</div>
					<div>1</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Scan Booster</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Copper</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power">-3</td></tr
		><tr
			><td>Miscellaneous</td><td>Scan Booster - Advanced</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Comm Relay</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Isocentered Magnet</div>
					<div>1</div>
				</div></td
			><td class="table-cell-power">-6</td></tr
		><tr
			><td>Miscellaneous</td><td>Scan Booster - Military Grade</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>6</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Comm Relay</div>
					<div>2</div>
				</div>
				<div class="table-rescom-container">
					<div>Paramagnon Conductor</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Supercooled Magnet</div>
					<div>1</div>
				</div></td
			><td class="table-cell-power">-12</td></tr
		><tr
			><td>Miscellaneous</td><td>Cargo Link</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>12</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>20</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Cargo Link - Inter-System</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>12</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>20</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Comm Relay</div>
					<div>1</div>
				</div>
				<div class="table-rescom-container">
					<div>Reactive Gauge</div>
					<div>3</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Crew Station</td><td
				><div class="table-rescom-container">
					<div>Nickel</div>
					<div>3</div>
				</div>
				<div class="table-rescom-container">
					<div>Aluminum</div>
					<div>5</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>2</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Landing Pad with Shipbuilder</td><td
				><div class="table-rescom-container">
					<div>Iron</div>
					<div>30</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Adaptive Frame</div>
					<div>18</div>
				</div>
				<div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Landing Pad - Small</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>8</div>
				</div>
				<div class="table-rescom-container">
					<div>Iron</div>
					<div>20</div>
				</div></td
			><td></td><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Mission Board</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Constellation Mission Board</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		><tr
			><td>Miscellaneous</td><td>Self-Service Bounty Clearance</td><td
				><div class="table-rescom-container">
					<div>Aluminum</div>
					<div>4</div>
				</div>
				<div class="table-rescom-container">
					<div>Beryllium</div>
					<div>2</div>
				</div></td
			><td
				><div class="table-rescom-container">
					<div>Zero Wire</div>
					<div>2</div>
				</div></td
			><td class="table-cell-power"></td></tr
		></tbody
	>
</table>
