#pragma once

#include "core/world/world.h"
#include "session/tick_clock.h"

#include <cstdint>

namespace tribes::session {

/// One running game: the world and the clock that drives it.
class Match final {
public:
	explicit Match(std::uint64_t seed);

	/// Time has passed, the world catches up with it.
	void pass_time(std::int64_t microseconds);

	/// Everything there is to see. Only the match itself may change it.
	const core::World &world() const;

private:
	core::World world_;
	TickClock clock_;
};

} // namespace tribes::session
