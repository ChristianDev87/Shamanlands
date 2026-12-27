cmake_minimum_required(VERSION 3.25)
project(Shamanlands VERSION 0.1.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)
set(CMAKE_EXPORT_COMPILE_COMMANDS ON)
# Whoever does not say which kind they want gets the fast one
get_property(SEVERAL_CONFIGURATIONS GLOBAL PROPERTY GENERATOR_IS_MULTI_CONFIG)
if(NOT SEVERAL_CONFIGURATIONS AND NOT CMAKE_BUILD_TYPE)
	set(CMAKE_BUILD_TYPE Release CACHE STRING "" FORCE)
endif()
include(cmake/foreign_code.cmake)
include(cmake/compilers.cmake)
option(TRIBES_BUILD_VIEW "Build the display as well, not only core, session and tests" ON)

add_subdirectory(source/core)
add_subdirectory(source/session)
if(TRIBES_BUILD_VIEW)
	tribes_provide_python()
	add_subdirectory(source/view)
	add_subdirectory(source/app)
endif()

# Development environments show the parts of the program in a folder of their own, only what one can start is at the top
set_property(GLOBAL PROPERTY USE_FOLDERS ON)
enable_testing()
add_subdirectory(tests)
