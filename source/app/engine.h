#pragma once

#include <godot_cpp/classes/godot_instance.hpp>

#include <span>

namespace tribes::app {

/// Godot, running inside this program. There can only be one, and it cannot be started a second time.
class Engine final {
public:
	Engine() = default;
	Engine(const Engine &) = delete;
	Engine &operator=(const Engine &) = delete;
	Engine(Engine &&) = delete;
	Engine &operator=(Engine &&) = delete;
	/// Closes the window and cleans up. Written by hand because Godot demands its own way of ending.
	~Engine();

	/// Opens the window with the first scene. `arguments` are those of main, the program itself comes first. False if
	/// that failed, Godot has then already written down why.
	bool start(std::span<char *const> arguments);

	/// Handles mouse and keyboard, moves the game on and draws. False once the player has closed the game.
	bool show_next_picture();

private:
	/// Belongs to Godot, empty before the start.
	godot::GodotInstance *godot_ = nullptr;
};

} // namespace tribes::app
