#include "core/chance/random.h"

#include "core/support/check.h"

namespace tribes::core {

namespace {

// SplitMix64, the numbers belong to the method
constexpr std::uint64_t STEP = 0x9E3779B97F4A7C15;
constexpr std::uint64_t FIRST_FACTOR = 0xBF58476D1CE4E5B9;
constexpr std::uint64_t SECOND_FACTOR = 0x94D049BB133111EB;

} // namespace

Random::Random(std::uint64_t seed) : state_(seed) {}

std::int32_t Random::below(std::int32_t limit) {
	TRIBES_CHECK(limit > 0);
	return static_cast<std::int32_t>(next() % static_cast<std::uint64_t>(limit));
}

std::uint64_t Random::state() const {
	return state_;
}

std::uint64_t Random::next() {
	state_ += STEP;
	std::uint64_t mixed = state_;
	mixed = (mixed ^ (mixed >> 30U)) * FIRST_FACTOR;
	mixed = (mixed ^ (mixed >> 27U)) * SECOND_FACTOR;
	return mixed ^ (mixed >> 31U);
}

} // namespace tribes::core
