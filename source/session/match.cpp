#include "session/match.h"

namespace tribes::session {

Match::Match(std::uint64_t seed) : world_(seed), clock_(core::TICKS_PER_SECOND) {}

void Match::pass_time(std::int64_t microseconds) {
	const std::int32_t due = clock_.pass(microseconds);
	for (std::int32_t i = 0; i < due; i++) {
		world_.advance();
	}
}

const core::World &Match::world() const {
	return world_;
}

} // namespace tribes::session
