#include "core/world/world.h"

#include <doctest.h>

using tribes::core::World;

TEST_CASE("The same seed leads to the same game") {
	World first(7);
	World second(7);
	for (int i = 0; i < 100; i++) {
		first.advance();
		second.advance();
		CHECK(first.checksum() == second.checksum());
	}
	CHECK(first.tick() == 100);
}

TEST_CASE("The checksum tells different states apart") {
	World world(7);
	const auto at_start = world.checksum();
	world.advance();
	CHECK(world.checksum() != at_start);
	CHECK(World(8).checksum() != at_start);
}
