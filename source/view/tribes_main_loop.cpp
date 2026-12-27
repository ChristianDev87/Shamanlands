#include "view/tribes_main_loop.h"

#include "view/tribes_game.h"

#include <godot_cpp/classes/window.hpp>

namespace tribes::view {

void TribesMainLoop::_initialize() {
	get_root()->add_child(memnew(TribesGame));
}

} // namespace tribes::view
