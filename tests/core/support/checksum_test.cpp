#include "core/support/checksum.h"

#include <doctest.h>

using tribes::core::Checksum;

TEST_CASE("The checksum depends on values and their order") {
	Checksum first;
	first.add(1);
	first.add(2);
	Checksum swapped;
	swapped.add(2);
	swapped.add(1);
	Checksum same;
	same.add(1);
	same.add(2);
	CHECK(first.value() != swapped.value());
	CHECK(first.value() == same.value());
	CHECK(Checksum().value() != first.value());
}
