#pragma once

#include "session/match.h"

#include <godot_cpp/classes/label.hpp>
#include <godot_cpp/classes/node.hpp>

namespace tribes::view {

/// The root of everything visible. Drives the match and shows how far it is.
class TribesGame final : public godot::Node {
	GDCLASS(TribesGame, godot::Node)

public:
	TribesGame();

	void _ready() override;
	void _process(double delta) override;

protected:
	/// Godot looks for this method by name. Nothing is offered to scripts, there are none.
	static void _bind_methods() {}

private:
	session::Match match_;
	/// Belongs to the scene tree.
	godot::Label *caption_ = nullptr;
};

} // namespace tribes::view
