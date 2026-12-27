#include "session/tick_clock.h"

#include "core/support/check.h"

#include <algorithm>

namespace tribes::session {

namespace {

constexpr std::int64_t MICROSECONDS_PER_SECOND = 1'000'000;

// After a long pause, for example while the window is dragged, the game does not try to catch up with everything
constexpr std::int64_t LONGEST_STEP = MICROSECONDS_PER_SECOND / 4;

} // namespace

TickClock::TickClock(std::int32_t ticks_per_second) : tick_length_(MICROSECONDS_PER_SECOND / ticks_per_second) {}

std::int32_t TickClock::pass(std::int64_t microseconds) {
	TRIBES_CHECK(microseconds >= 0);
	waiting_ += std::min(microseconds, LONGEST_STEP);
	const std::int64_t due = waiting_ / tick_length_;
	waiting_ -= due * tick_length_;
	return static_cast<std::int32_t>(due);
}

std::int32_t TickClock::thousandths_to_next() const {
	return static_cast<std::int32_t>(waiting_ * 1000 / tick_length_);
}

} // namespace tribes::session
