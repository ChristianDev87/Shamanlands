include(${CMAKE_SOURCE_DIR}/cmake/godot_cpp.cmake)
add_library(view STATIC register_types.cpp tribes_game.cpp tribes_main_loop.cpp)
target_link_libraries(view PUBLIC session godot-cpp)
set_target_properties(view PROPERTIES FOLDER intern)
