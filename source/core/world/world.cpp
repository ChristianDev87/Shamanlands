#include "core/world/world.h"

#include "core/support/checksum.h"

namespace tribes::core {

World::World(std::uint64_t seed) : random_(seed) {}

void World::advance() {
	tick_++;
	// The areas act here, one line each. Their order is part of the rules of the game
}

std::uint32_t World::tick() const {
	return tick_;
}

std::uint64_t World::checksum() const {
	Checksum sum;
	sum.add(tick_);
	sum.add(random_.state());
	return sum.value();
}

} // namespace tribes::core
