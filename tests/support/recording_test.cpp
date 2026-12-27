#include "support/recording.h"

#include <doctest.h>

using tribes::tests::Recording;

TEST_CASE("A recording returns values by scene, step and part") {
	const auto recording = Recording::from_text("map1 5 heights=ff starts=a\nmap2 5 heights=1\n");
	REQUIRE(recording.has_value());
	CHECK(recording->value({"map1", 5, "heights"}) == 255);
	CHECK(recording->value({"map1", 5, "starts"}) == 10);
	CHECK(recording->value({"map2", 5, "heights"}) == 1);
	CHECK_FALSE(recording->value({"map2", 6, "heights"}).has_value());
}

TEST_CASE("Broken recordings are reported, not ignored") {
	CHECK_FALSE(Recording::from_text("map1 five heights=ff\n").has_value());
	CHECK_FALSE(Recording::from_text("map1 5 heights\n").has_value());
	CHECK_FALSE(Recording::from_text("map1 5 heights=xy\n").has_value());
	CHECK_FALSE(Recording::load("gibt_es_nicht.txt").has_value());
}
