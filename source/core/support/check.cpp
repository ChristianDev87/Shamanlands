#include "core/support/check.h"

#include <cstdio>
#include <cstdlib>

namespace tribes::core {

void stop_at_broken_rule(const char *rule, const char *file, int line) {
	std::fprintf(stderr, "BROKEN RULE: %s (%s:%d)\n", rule, file, line);
	std::fflush(stderr);
	std::abort();
}

} // namespace tribes::core
