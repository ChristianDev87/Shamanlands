#pragma once

#include <cstdint>

namespace tribes::core {

/// Adds up numbers in order (FNV-1a). Two equal checksums mean that two states are equal. The recorder of the old
/// project works it out in the same way.
class Checksum final {
public:
	/// The next number.
	void add(std::uint64_t value);

	/// Everything added so far.
	std::uint64_t value() const;

private:
	std::uint64_t sum_ = 0xCBF29CE484222325;
};

} // namespace tribes::core
