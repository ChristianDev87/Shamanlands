#include "session/match.h"

#include <doctest.h>

using tribes::session::Match;

TEST_CASE("A match only advances with time") {
	Match match(7);
	match.pass_time(10'000);
	CHECK(match.world().tick() == 0);
	match.pass_time(80'000);
	CHECK(match.world().tick() == 1);
}
