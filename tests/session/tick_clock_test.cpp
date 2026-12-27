#include "session/tick_clock.h"

#include <doctest.h>

#include <cstdint>

using tribes::session::TickClock;

namespace {

/// Ticks within one second at this frame rate.
std::int32_t ticks_in_one_second(std::int64_t pictures_per_second) {
	TickClock clock(12);
	std::int32_t ticks = 0;
	for (std::int64_t i = 0; i < pictures_per_second; i++) {
		ticks += clock.pass(1'000'000 / pictures_per_second);
	}
	return ticks;
}

} // namespace

TEST_CASE("The game runs at the same speed at any frame rate") {
	CHECK(ticks_in_one_second(20) == 12);
	// The microseconds lost to rounding may push the last tick into the next second
	CHECK(ticks_in_one_second(60) >= 11);
	CHECK(ticks_in_one_second(60) <= 12);
	CHECK(ticks_in_one_second(1000) == 12);
}

TEST_CASE("After a long pause the game catches up at most a quarter of a second") {
	TickClock clock(12);
	CHECK(clock.pass(60'000'000) == 3);
}

TEST_CASE("The progress to the next tick grows and then starts over") {
	TickClock clock(10);
	CHECK(clock.pass(50'000) == 0);
	CHECK(clock.thousandths_to_next() == 500);
	CHECK(clock.pass(50'000) == 1);
	CHECK(clock.thousandths_to_next() == 0);
}
