#pragma once

#include <gdextension_interface.h>

namespace tribes::view {

/// Makes the classes of the game known to Godot. Godot calls this itself while it starts, see app/engine.cpp.
GDExtensionBool initialize_types(GDExtensionInterfaceGetProcAddress get_proc_address,
		GDExtensionClassLibraryPtr library, GDExtensionInitialization *initialization);

} // namespace tribes::view
