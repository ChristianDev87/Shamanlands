#include "app/engine.h"

#include "view/register_types.h"

#include <gdextension_interface.h>
#include <godot_cpp/godot.hpp>

#include <filesystem>
#include <string>
#include <vector>

// The two functions of the Godot library, see core/extension/libgodot.h in the source code of Godot
extern "C" {
GDExtensionObjectPtr libgodot_create_godot_instance(
		int argc, char *argv[], GDExtensionInitializationFunction initialization);
void libgodot_destroy_godot_instance(GDExtensionObjectPtr instance);
}

// From Windows itself, windows.h would bring thousands of names along
// NOLINTNEXTLINE(readability-identifier-naming)
extern "C" __declspec(dllimport) void __stdcall DisableProcessWindowsGhosting();

namespace tribes::app {

Engine::~Engine() {
	if (godot_ != nullptr) {
		libgodot_destroy_godot_instance(godot_->_owner);
	}
}

bool Engine::start(std::span<char *const> arguments) {
	// The first start takes a while, because the graphics driver prepares everything. Windows must not declare the
	// window dead meanwhile. Godot does the same in its own main, which is not used here
	DisableProcessWindowsGhosting();
	// The data lie next to the program
	const std::filesystem::path program = std::filesystem::absolute(arguments.front());
	const std::string data_folder = (program.parent_path() / "data").string();
	// Godot begins with a class of this project instead of a scene file. The window is borderless on the whole main
	// monitor
	std::vector<std::string> words = {
			arguments.front(), "--path", data_folder, "--main-loop", "TribesMainLoop", "--fullscreen"};
	words.insert(words.end(), arguments.begin() + 1, arguments.end());
	// Godot wants the old form: a list of pointers to texts
	std::vector<char *> pointers;
	pointers.reserve(words.size());
	for (std::string &word : words) {
		pointers.push_back(word.data());
	}
	GDExtensionObjectPtr created =
			libgodot_create_godot_instance(static_cast<int>(pointers.size()), pointers.data(), view::initialize_types);
	if (created == nullptr) {
		return false;
	}
	godot_ = godot::Object::cast_to<godot::GodotInstance>(godot::internal::get_object_instance_binding(created));
	return godot_ != nullptr && godot_->start();
}

bool Engine::show_next_picture() {
	return !godot_->iteration();
}

} // namespace tribes::app
