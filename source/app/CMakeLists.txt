# Godot as a library. Whoever builds the game without having it gets it now, once
if(MSVC)
	set(GODOT_COMPILER visual-studio)
else()
	get_filename_component(GODOT_COMPILER "${CMAKE_CXX_COMPILER}" DIRECTORY)
endif()
set(GODOT_SCRIPT "${CMAKE_SOURCE_DIR}/cmake/build_godot.cmake")
add_custom_command(OUTPUT "${GODOT_FOLDER}/bin/libgodot.dll"
	COMMAND ${CMAKE_COMMAND} "-DVERSION=${GODOT_VERSION}" "-DCOMMIT=${GODOT_COMMIT}" "-DFOLDER=${GODOT_FOLDER}"
	"-DWORK=${CMAKE_BINARY_DIR}/godot"
	"-DCOMPILER=${GODOT_COMPILER}" "-DPYTHON=${PYTHON}" -P "${GODOT_SCRIPT}"
	DEPENDS "${GODOT_SCRIPT}" "${CMAKE_SOURCE_DIR}/cmake/foreign_code.cmake"
	COMMENT "Checking for Godot ${GODOT_VERSION}" VERBATIM USES_TERMINAL)

# The linker wants a file that lists the functions of the library. Every compiler makes its own
set(LIBGODOT_LINK_FILE "${CMAKE_CURRENT_BINARY_DIR}/libgodot.lib")
set(LIBGODOT_FUNCTIONS "${CMAKE_CURRENT_SOURCE_DIR}/libgodot.def")
if(MSVC)
	execute_process(COMMAND "${CMAKE_AR}" /nologo "/def:${LIBGODOT_FUNCTIONS}" /machine:x64 "/out:${LIBGODOT_LINK_FILE}"
		OUTPUT_QUIET COMMAND_ERROR_IS_FATAL ANY)
else()
	execute_process(COMMAND "${CMAKE_DLLTOOL}" -d "${LIBGODOT_FUNCTIONS}" -l "${LIBGODOT_LINK_FILE}"
		COMMAND_ERROR_IS_FATAL ANY)
endif()

add_executable(Shamanlands WIN32 engine.cpp main.cpp "${GODOT_FOLDER}/bin/libgodot.dll")
set_source_files_properties("${GODOT_FOLDER}/bin/libgodot.dll" PROPERTIES GENERATED ON HEADER_FILE_ONLY ON)
set_property(TARGET Shamanlands APPEND PROPERTY LINK_DEPENDS "${GODOT_FOLDER}/bin/libgodot.dll")
if(MSVC)
	# Knows manifests by itself. A program with a window begins with main here as well, not with WinMain
	target_sources(Shamanlands PRIVATE app.manifest)
	target_link_options(Shamanlands PRIVATE /ENTRY:mainCRTStartup)
else()
	enable_language(RC)
	# Lies next to the compiler, which does not have to be in the search path. CMake only knows the bare name
	find_program(WINDRES windres HINTS "${GODOT_COMPILER}" REQUIRED)
	set(CMAKE_RC_COMPILER "${WINDRES}")
	target_sources(Shamanlands PRIVATE app.rc)
endif()
target_link_libraries(Shamanlands PRIVATE view "${LIBGODOT_LINK_FILE}")

# The finished game: a folder with the program, two libraries and the licences. The player gets exactly this
set(GAME_FOLDER "${CMAKE_BINARY_DIR}/game")
set_target_properties(Shamanlands PROPERTIES RUNTIME_OUTPUT_DIRECTORY "$<1:${GAME_FOLDER}>")
# Godot does not start without a file of this name. It only holds the name of the game, the rest is done in engine.cpp
file(CONFIGURE OUTPUT "${CMAKE_CURRENT_BINARY_DIR}/project.godot" CONTENT
	"config_version=5\n\n[application]\n\nconfig/name=\"${PROJECT_NAME}\"\n")
# The list of all script classes, which Godot looks for at every start. There are none
file(CONFIGURE OUTPUT "${CMAKE_CURRENT_BINARY_DIR}/global_script_class_cache.cfg" CONTENT "list=[]\n")
add_custom_command(TARGET Shamanlands POST_BUILD
	COMMAND ${CMAKE_COMMAND} -E copy_directory "${GODOT_FOLDER}/bin" "${GAME_FOLDER}"
	COMMAND ${CMAKE_COMMAND} -E copy_directory "${GODOT_FOLDER}/licenses" "${GAME_FOLDER}/licenses"
	COMMAND ${CMAKE_COMMAND} -E make_directory "${GAME_FOLDER}/data/.godot"
	COMMAND ${CMAKE_COMMAND} -E copy_if_different "${CMAKE_CURRENT_BINARY_DIR}/project.godot" "${GAME_FOLDER}/data"
	COMMAND ${CMAKE_COMMAND} -E copy_if_different
	"${CMAKE_CURRENT_BINARY_DIR}/global_script_class_cache.cfg" "${GAME_FOLDER}/data/.godot"
	VERBATIM)
if(TRIBES_RUNTIME_FILES)
	add_custom_command(TARGET Shamanlands POST_BUILD
		COMMAND ${CMAKE_COMMAND} -E copy_if_different ${TRIBES_RUNTIME_FILES} "${GAME_FOLDER}" VERBATIM)
endif()
# Visual Studio starts this one with F5, and in the right folder
set_property(DIRECTORY ${CMAKE_SOURCE_DIR} PROPERTY VS_STARTUP_PROJECT Shamanlands)
set_target_properties(Shamanlands PROPERTIES VS_DEBUGGER_WORKING_DIRECTORY "${GAME_FOLDER}")
