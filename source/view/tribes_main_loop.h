#pragma once

#include <godot_cpp/classes/scene_tree.hpp>

namespace tribes::view {

/// What Godot runs after the start, named in app/engine.cpp. Puts the game into the window, so that no scene file
/// is needed.
class TribesMainLoop final : public godot::SceneTree {
	GDCLASS(TribesMainLoop, godot::SceneTree)

public:
	void _initialize() override;

protected:
	/// Godot looks for this method by name. Nothing is offered to scripts, there are none.
	static void _bind_methods() {}
};

} // namespace tribes::view
