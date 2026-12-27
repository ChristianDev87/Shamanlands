# godot-cpp, the way from C++ to Godot. Built here directly, because its own CMake files bring many options and a target
# that development environments offer to start although it is no program.
tribes_download(godot_cpp_code https://github.com/godotengine/godot-cpp.git ${GODOT_CPP_COMMIT})
set(GODOT_CPP_FOLDER "${godot_cpp_code_SOURCE_DIR}")
set(GENERATED "${CMAKE_BINARY_DIR}/godot-cpp")
set(USED_CLASSES "${CMAKE_SOURCE_DIR}/source/view/used_godot_classes.json")

# Python writes a part of the source code, only for the classes in the list. Done again when the list changes
set_property(DIRECTORY APPEND PROPERTY CMAKE_CONFIGURE_DEPENDS "${USED_CLASSES}")
file(SHA256 "${USED_CLASSES}" LIST_STATE)
string(APPEND LIST_STATE " ${GODOT_CPP_COMMIT}")
set(LAST_STATE "")
if(EXISTS "${GENERATED}/state.txt")
	file(READ "${GENERATED}/state.txt" LAST_STATE)
endif()
if(NOT LAST_STATE STREQUAL LIST_STATE)
	message(STATUS "Generating the Godot bindings")
	file(REMOVE_RECURSE "${GENERATED}/gen")
	file(MAKE_DIRECTORY "${GENERATED}")
	string(JOIN "; " WRITE_CODE
		"import json, build_profile, binding_generator"
		"used = build_profile.generate_trimmed_api('gdextension/extension_api-4-7.json', r'${USED_CLASSES}')"
		"file = open(r'${GENERATED}/extension_api.json', 'w', encoding='utf-8')"
		"json.dump(used, file)"
		"file.close()"
		"binding_generator.generate_bindings(file.name, 'gdextension/gdextension_interface.json', 'True', output_dir=r'${GENERATED}')")
	execute_process(COMMAND "${PYTHON}" -B -c "${WRITE_CODE}"
		WORKING_DIRECTORY "${GODOT_CPP_FOLDER}" COMMAND_ERROR_IS_FATAL ANY)
	file(WRITE "${GENERATED}/state.txt" "${LIST_STATE}")
endif()

file(GLOB_RECURSE GODOT_CPP_SOURCES "${GODOT_CPP_FOLDER}/src/*.cpp" "${GENERATED}/gen/src/*.cpp")
add_library(godot-cpp STATIC EXCLUDE_FROM_ALL ${GODOT_CPP_SOURCES})
set_target_properties(godot-cpp PROPERTIES CXX_STANDARD 17 FOLDER intern)
target_include_directories(godot-cpp SYSTEM PUBLIC "${GENERATED}/gen/include" "${GODOT_CPP_FOLDER}/include")
# The same switches as in the CMake files of godot-cpp
target_compile_definitions(godot-cpp PUBLIC GDEXTENSION THREADS_ENABLED WINDOWS_ENABLED)
if(MSVC)
	target_compile_definitions(godot-cpp PUBLIC TYPED_METHOD_BIND NOMINMAX _HAS_EXCEPTIONS=0)
	target_compile_options(godot-cpp PUBLIC /utf-8 /Zc:__cplusplus PRIVATE /W0 /MP4)
else()
	target_compile_options(godot-cpp PRIVATE -fno-exceptions -w)
	target_link_options(godot-cpp PUBLIC -Wl,--no-undefined -Wl,--gc-sections $<$<CONFIG:Release>:-s>)
endif()
