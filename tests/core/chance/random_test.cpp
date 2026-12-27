#include "core/chance/random.h"

#include "support/recording.h"

#include <doctest.h>

#include <cstdint>
#include <limits>
#include <string>

using tribes::core::Random;
using tribes::tests::Recording;

TEST_CASE("Random produces the recorded sequence") {
	const auto recording = Recording::load("chance.txt");
	REQUIRE(recording.has_value());
	for (const std::uint64_t seed : {std::uint64_t{0}, std::uint64_t{7}, std::numeric_limits<std::uint64_t>::max()}) {
		const std::string scene = "seed" + std::to_string(seed);
		CAPTURE(scene);
		Random random(seed);
		for (std::uint64_t step = 0; step < 20; step++) {
			CAPTURE(step);
			CHECK(recording->value({scene, step, "below1000"}) == static_cast<std::uint64_t>(random.below(1000)));
		}
	}
}

TEST_CASE("Random numbers stay below the limit") {
	Random random(1);
	for (int i = 0; i < 1000; i++) {
		const std::int32_t number = random.below(3);
		CHECK(number >= 0);
		CHECK(number < 3);
	}
}
