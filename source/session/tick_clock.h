#pragma once

#include <cstdint>

namespace tribes::session {

/// Turns the uneven time between two pictures into even ticks. This way the speed of the game never depends on the
/// graphics card.
class TickClock final {
public:
	explicit TickClock(std::int32_t ticks_per_second);

	/// Time has passed. Returns how many ticks are due now.
	std::int32_t pass(std::int64_t microseconds);

	/// How far it is from the last tick to the next one, 0 to 999 thousandths. The display glides in between.
	std::int32_t thousandths_to_next() const;

private:
	std::int64_t tick_length_;
	std::int64_t waiting_ = 0;
};

} // namespace tribes::session
