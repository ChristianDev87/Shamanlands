#pragma once

#include <cstdint>
#include <expected>
#include <map>
#include <optional>
#include <string>

namespace tribes::tests {

/// Place of one value: scene, step and part.
struct RecordedPlace {
	std::string scene;
	std::uint64_t step = 0;
	std::string part;

	auto operator<=>(const RecordedPlace &other) const = default;
};

/// What the old project did, written down by its recorder. The tests compare the new code with it.
class Recording final {
public:
	/// Reads a file from tests/recordings. The error is a German text.
	static std::expected<Recording, std::string> load(const std::string &file_name);

	/// Understands the text of such a file.
	static std::expected<Recording, std::string> from_text(const std::string &text);

	/// The recorded value, nothing if this place was never recorded.
	std::optional<std::uint64_t> value(const RecordedPlace &place) const;

private:
	std::map<RecordedPlace, std::uint64_t> values_;
};

} // namespace tribes::tests
