#pragma once

namespace tribes::core {

/// Writes down the broken rule and ends the program. Use the macro below.
[[noreturn]] void stop_at_broken_rule(const char *rule, const char *file, int line);

} // namespace tribes::core

/// For things that can never happen unless the code itself is wrong. Stays on in the finished game.
#define TRIBES_CHECK(rule)                                                                                             \
	do {                                                                                                               \
		if (!(rule)) {                                                                                                 \
			::tribes::core::stop_at_broken_rule(#rule, __FILE__, __LINE__);                                            \
		}                                                                                                              \
	} while (false)
