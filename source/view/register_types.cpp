#include "view/register_types.h"

#include "view/tribes_game.h"
#include "view/tribes_main_loop.h"

#include <godot_cpp/core/class_db.hpp>
#include <godot_cpp/godot.hpp>

namespace tribes::view {

namespace {

void register_types(godot::ModuleInitializationLevel level) {
	if (level == godot::MODULE_INITIALIZATION_LEVEL_SCENE) {
		GDREGISTER_CLASS(TribesGame);
		GDREGISTER_CLASS(TribesMainLoop);
	}
}

void unregister_types(godot::ModuleInitializationLevel /*level*/) {}

} // namespace

GDExtensionBool initialize_types(GDExtensionInterfaceGetProcAddress get_proc_address,
		GDExtensionClassLibraryPtr library, GDExtensionInitialization *initialization) {
	const godot::GDExtensionBinding::InitObject init(get_proc_address, library, initialization);
	init.register_initializer(register_types);
	init.register_terminator(unregister_types);
	init.set_minimum_library_initialization_level(godot::MODULE_INITIALIZATION_LEVEL_SCENE);
	return init.init();
}

} // namespace tribes::view
