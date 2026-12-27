#include "core/support/checksum.h"

namespace tribes::core {

namespace {

// The number belongs to the method
constexpr std::uint64_t FACTOR = 0x100000001B3;

} // namespace

void Checksum::add(std::uint64_t value) {
	sum_ = (sum_ ^ value) * FACTOR;
}

std::uint64_t Checksum::value() const {
	return sum_;
}

} // namespace tribes::core
