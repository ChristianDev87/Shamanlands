#include "app/engine.h"

#include <span>

/// Here everything begins. Godot is a library that is loaded and driven from here, not the other way round.
int main(int argc, char *argv[]) {
	tribes::app::Engine engine;
	if (!engine.start(std::span(argv, static_cast<std::size_t>(argc)))) {
		return 1;
	}
	while (engine.show_next_picture()) {
	}
	return 0;
}
