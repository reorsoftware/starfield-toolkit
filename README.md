# RST (Reor Starfield Toolkit)

This project uses data to make life a little easier in starfield.

If you'd like to contribute, please open an issue or create a fork and corresponding PR.

## Development
This project was created with SvelteKit. It uses the static adapter, which requires
that all routes are prerendered.


Run the project with:
```shell
npm run dev
```

> [!IMPORTANT]
> The project is built before deploying. You must test that the project builds and
works as intended after building. 

Test this with:
```shell
npm run build
```

## Contributing
We are currently missing a range of data on organic resources. This means:
- The calculator does not break down and display how to craft complex organics
- The planet page does not correctly display organic rarities.

If you want to contribute, this would be a good place to start. If you're more comfortable, 
check out the roadmap below. Each task is marked to indicate its difficulty 
(not necessarily effort required!):
- :white_check_mark: Task complete
- :green_circle: Easier
- :orange_circle: Standard
- :red_circle: Harder

### Roadmap
Tasks are in a vague order of attack, although this is not strict.

- :white_check_mark: Deploy toolkit
- :green_circle: Complete organic resource collection
- :green_circle: Add mass and value to manufactured resources
- :red_circle: Add organic crafting to the calculator
- :orange_circle: Change resource search to resource selection on the planet page
- :red_circle: Add node selection to calculator
- :green_circle: Add machine/workbench information to resources
- :orange_circle: Add machine/workbench information to calculator
- :red_circle: Automatically generate sharable transformed resource and crafting files at build-time 