#pragma once

#include <cstdint>

namespace tribes::core {

/// The only source of chance. The same seed gives the same sequence on every computer, and the same one as in the old
/// project, so that both can be compared tick by tick.
class Random final {
public:
	explicit Random(std::uint64_t seed);

	/// A number from 0 up to, but not including, `limit`.
	std::int32_t below(std::int32_t limit);

	/// The place in the sequence, for checksums and saved games.
	std::uint64_t state() const;

private:
	std::uint64_t next();

	std::uint64_t state_;
};

} // namespace tribes::core
