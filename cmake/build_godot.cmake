# Provides Godot as a library. Runs by itself with the first build of the game, see source/app/CMakeLists.txt, and does
# nothing when the right version is already there.
#
# VERSION is the name of a version of Godot, for example 4.7.1-stable, COMMIT the state of the source code it has to be.
# COMPILER is `visual-studio` or the folder with g++.exe of a MinGW. The finished library works with all compilers.
# FOLDER gets `bin` with the library and `licenses`. Until it is finished WORK holds the source code, best in the build
# folder: development environments read every file that appears elsewhere in the project.
cmake_minimum_required(VERSION 3.25)

set(SCONS "scons==4.11.1 --hash=sha256:454cef364348053422696e3d2ecb4fa593c96a624f955842eaaea64f95c8d11d")
set(SETTINGS
	platform=windows arch=x86_64 target=template_release library_type=shared_library
	# Needs files that are missing or not wanted
	d3d12=no angle=no accesskit=no winrt=no
	# The game starts with a folder next to it
	disable_path_overrides=no
	# No scripts at all, and nothing for glasses or phones
	module_gdscript_enabled=no module_openxr_enabled=no module_webxr_enabled=no module_mobile_vr_enabled=no
	debug_symbols=no lto=none progress=no)

# What the finished library was built from. A new version or other settings build it again
set(WANTED "${VERSION} ${SETTINGS}")
if(EXISTS "${FOLDER}/version.txt" AND EXISTS "${FOLDER}/bin/libgodot.dll")
	file(READ "${FOLDER}/version.txt" FOUND)
	if(FOUND STREQUAL WANTED)
		file(TOUCH "${FOLDER}/bin/libgodot.dll") # newer than this file, so nobody asks again
		return()
	endif()
endif()

# What an interrupted build has already downloaded stays
set(SOURCE "${WORK}/source")
set(SCONS_FOLDER "${WORK}/scons")
set(DOWNLOADED "")
if(EXISTS "${SOURCE}/downloaded.txt")
	file(READ "${SOURCE}/downloaded.txt" DOWNLOADED)
endif()
if(NOT DOWNLOADED STREQUAL VERSION)
	message("Downloading Godot ${VERSION} ...")
	file(REMOVE_RECURSE "${SOURCE}")
	execute_process(COMMAND git -c core.longpaths=true -c advice.detachedHead=false clone --quiet --depth 1
		--branch ${VERSION} https://github.com/godotengine/godot.git "${SOURCE}" COMMAND_ERROR_IS_FATAL ANY)
	execute_process(COMMAND git -C "${SOURCE}" rev-parse HEAD OUTPUT_VARIABLE FOUND_COMMIT
		OUTPUT_STRIP_TRAILING_WHITESPACE COMMAND_ERROR_IS_FATAL ANY)
	if(NOT FOUND_COMMIT STREQUAL COMMIT)
		file(REMOVE_RECURSE "${SOURCE}")
		message(FATAL_ERROR "Unexpected source code of Godot: got commit ${FOUND_COMMIT}, expected ${COMMIT}")
	endif()
	file(WRITE "${SOURCE}/downloaded.txt" "${VERSION}")
endif()
if(NOT EXISTS "${SCONS_FOLDER}/SCons")
	file(WRITE "${WORK}/scons.txt" "${SCONS}\n")
	execute_process(COMMAND "${PYTHON}" -m pip install --quiet --disable-pip-version-check --no-cache-dir --no-deps
		--only-binary :all: --require-hashes --target "${SCONS_FOLDER}" -r "${WORK}/scons.txt"
		COMMAND_ERROR_IS_FATAL ANY)
	file(REMOVE "${WORK}/scons.txt")
endif()

# Without what the development environment has set for the game, otherwise Godot would mix two compilers
foreach(name VCINSTALLDIR VCTOOLSINSTALLDIR VCToolsVersion VSINSTALLDIR VSCMD_ARG_TGT_ARCH VSCMD_VER INCLUDE LIB LIBPATH
		EXTERNAL_INCLUDE CL _CL_ LINK _LINK_ Platform MSYSTEM MINGW_PREFIX MAKEFLAGS PYTHONHOME)
	unset(ENV{${name}})
endforeach()
set(ENV{PYTHONPATH} "${SCONS_FOLDER}")
if(NOT COMPILER STREQUAL "visual-studio")
	# Not every MinGW can build in libwinpthread, so it stays a file of its own
	set(MINGW_SETTINGS use_mingw=yes use_static_cpp=no "linkflags=-static-libgcc -static-libstdc++")
	set(ENV{PATH} "${COMPILER};$ENV{SystemRoot}/System32")
endif()

# A big computer keeps two cores for everything else. CMAKE_BUILD_PARALLEL_LEVEL sets another number, as usual with CMake
if("$ENV{CMAKE_BUILD_PARALLEL_LEVEL}" MATCHES "^[1-9][0-9]*$")
	set(CORES $ENV{CMAKE_BUILD_PARALLEL_LEVEL})
else()
	cmake_host_system_information(RESULT CORES QUERY NUMBER_OF_LOGICAL_CORES)
	if(CORES GREATER 8)
		math(EXPR CORES "${CORES} - 2")
	endif()
endif()

message("Building Godot. This happens only once and takes about 5 to 60 minutes, depending on the computer (${CORES} cores).")
execute_process(COMMAND "${PYTHON}" -m SCons -j${CORES} ${SETTINGS} ${MINGW_SETTINGS}
	WORKING_DIRECTORY "${SOURCE}" COMMAND_ERROR_IS_FATAL ANY)

file(REMOVE_RECURSE "${FOLDER}/bin" "${FOLDER}/licenses")
file(MAKE_DIRECTORY "${FOLDER}/bin" "${FOLDER}/licenses")
file(GLOB BUILT "${SOURCE}/bin/*.dll")
file(COPY_FILE "${BUILT}" "${FOLDER}/bin/libgodot.dll")
if(MINGW_SETTINGS)
	file(COPY "${COMPILER}/libwinpthread-1.dll" DESTINATION "${FOLDER}/bin")
endif()
foreach(text LICENSE.txt COPYRIGHT.txt)
	file(COPY_FILE "${SOURCE}/${text}" "${FOLDER}/licenses/GODOT_${text}")
endforeach()
file(WRITE "${FOLDER}/version.txt" "${WANTED}")
# Almost two gigabytes that nobody needs any more
file(REMOVE_RECURSE "${WORK}")
message("Godot is ready.")
