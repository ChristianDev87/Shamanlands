# Everything that differs between the compilers stands here and nowhere else. Tested with Visual Studio (MSVC) and
# GCC, no matter which development environment starts it.

# `rules` applies to all code of this project, but not to foreign code
add_library(rules INTERFACE)
target_include_directories(rules INTERFACE ${CMAKE_SOURCE_DIR}/source)

# Files that have to lie next to the finished program, so that the player installs nothing
set(TRIBES_RUNTIME_FILES "")

if(MSVC)
	target_compile_options(rules INTERFACE /W4 /WX /permissive- /utf-8 /Zc:__cplusplus)
	# The library of the compiler goes into the program
	set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded")
	# Programs for debugging use the same library, godot-cpp does so as well
	string(REPLACE "/RTC1" "" CMAKE_CXX_FLAGS_DEBUG "${CMAKE_CXX_FLAGS_DEBUG}")
else()
	target_compile_options(rules INTERFACE -Wall -Wextra -Wpedantic -Wshadow -Wconversion -Wsign-conversion
		-Wold-style-cast -Woverloaded-virtual -Wnon-virtual-dtor -Werror)
endif()

if(MINGW)
	# The library of the compiler goes into the program. Only libwinpthread stays a file: not every MinGW can build it in,
	# the one that comes with CLion for example cannot
	add_link_options(-static-libgcc -static-libstdc++)
	get_filename_component(COMPILER_FOLDER "${CMAKE_CXX_COMPILER}" DIRECTORY)
	set(TRIBES_RUNTIME_FILES "${COMPILER_FOLDER}/libwinpthread-1.dll")
endif()
