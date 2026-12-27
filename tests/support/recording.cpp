#include "support/recording.h"

#include <charconv>
#include <filesystem>
#include <fstream>
#include <sstream>

namespace tribes::tests {

namespace {

constexpr int DECIMAL = 10;
constexpr int HEXADECIMAL = 16;

std::optional<std::uint64_t> number_from(const std::string &text, int base) {
	std::uint64_t number = 0;
	const char *end = text.data() + text.size();
	const auto result = std::from_chars(text.data(), end, number, base);
	if (result.ec != std::errc() || result.ptr != end) {
		return std::nullopt;
	}
	return number;
}

} // namespace

std::expected<Recording, std::string> Recording::load(const std::string &file_name) {
	// As a path, a plain text would fail in folders with umlauts
	const std::ifstream file(std::filesystem::path(TRIBES_RECORDINGS) / file_name);
	if (!file) {
		return std::unexpected("Recording is missing: " + file_name);
	}
	std::ostringstream text;
	text << file.rdbuf();
	return from_text(text.str());
}

std::expected<Recording, std::string> Recording::from_text(const std::string &text) {
	Recording recording;
	std::istringstream lines(text);
	for (std::string line; std::getline(lines, line);) {
		std::istringstream words(line);
		std::string scene;
		std::string step_text;
		words >> scene >> step_text;
		const std::optional<std::uint64_t> step = number_from(step_text, DECIMAL);
		if (!step) {
			return std::unexpected("No step in line: " + line);
		}
		for (std::string word; words >> word;) {
			const std::size_t equals = word.find('=');
			const auto value =
					equals == std::string::npos ? std::nullopt : number_from(word.substr(equals + 1), HEXADECIMAL);
			if (!value) {
				return std::unexpected("No value in line: " + line);
			}
			recording.values_[{scene, *step, word.substr(0, equals)}] = *value;
		}
	}
	return recording;
}

std::optional<std::uint64_t> Recording::value(const RecordedPlace &place) const {
	const auto found = values_.find(place);
	return found == values_.end() ? std::nullopt : std::optional(found->second);
}

} // namespace tribes::tests
