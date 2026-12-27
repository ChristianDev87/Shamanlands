#include "view/tribes_game.h"

#include <cstdint>

namespace tribes::view {

namespace {

// Until there is a menu every match starts the same
constexpr std::uint64_t FIXED_SEED = 7;
constexpr double MICROSECONDS_PER_SECOND = 1'000'000.0;
constexpr int CAPTION_SIZE = 32;
constexpr float MARGIN = 24.0F;

} // namespace

TribesGame::TribesGame() : match_(FIXED_SEED) {}

void TribesGame::_ready() {
	caption_ = memnew(godot::Label);
	add_child(caption_);
	caption_->set_position({MARGIN, MARGIN});
	caption_->add_theme_font_size_override("font_size", CAPTION_SIZE);
}

void TribesGame::_process(double delta) {
	match_.pass_time(static_cast<std::int64_t>(delta * MICROSECONDS_PER_SECOND));
	caption_->set_text(godot::vformat(U"Shamanlands, Grundgerüst: Takt %d", match_.world().tick()));
}

} // namespace tribes::view
