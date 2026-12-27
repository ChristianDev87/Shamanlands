#pragma once

#include "core/chance/random.h"

#include <cstdint>

namespace tribes::core {

/// How many ticks the game runs per second, as in the original.
inline constexpr std::int32_t TICKS_PER_SECOND = 12;

/// The whole game. Owns all areas and lets them act once per tick, always in the same order.
class World final {
public:
	explicit World(std::uint64_t seed);

	/// Moves the game on by one tick.
	void advance();

	/// Ticks since the start.
	std::uint32_t tick() const;

	/// Two worlds with the same checksum are in the same state.
	std::uint64_t checksum() const;

private:
	Random random_;
	std::uint32_t tick_ = 0;
};

} // namespace tribes::core
