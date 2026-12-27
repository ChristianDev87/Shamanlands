# Foreign code, each in a fixed version. None of it lies in the project, it is downloaded when it is missing.
include(FetchContent)

set(DOCTEST_COMMIT "2d0a9359a60c51affe2a9bebb1be1dca47868151") # v2.5.3
set(GODOT_CPP_COMMIT "7d69bf214ce5f4bd2a75ce9047f606bdd536e679")
# Godot itself is built with the first build of the game and then kept here, for all build folders
# Not 4.7.2: with it Windows takes the window for dead after a few quiet seconds, see
# https://github.com/godotengine/godot/issues/124276
set(GODOT_VERSION "4.7.1-stable")
set(GODOT_COMMIT "a13da4feb8d8aefc283c3763d33a2f170a18d541")
set(GODOT_FOLDER "${CMAKE_SOURCE_DIR}/libraries/godot")

# The tools of Godot are written in Python. Nobody has to install it: this one lies in a folder and changes nothing on the
# computer. It is the official package of the Python Software Foundation.
set(PYTHON_VERSION "3.12.10")
set(PYTHON_SHA256 "0eb85c2dfccccf1b17352de4c397f69194035b7d37149eacc16f1147d93de3b8")
set(PYTHON "${CMAKE_SOURCE_DIR}/libraries/python/tools/python.exe")

function(tribes_provide_python)
	set(state "${CMAKE_SOURCE_DIR}/libraries/python/version.txt")
	if(EXISTS "${state}")
		file(READ "${state}" found)
		if(found STREQUAL PYTHON_VERSION)
			return()
		endif()
	endif()
	message(STATUS "Downloading Python ${PYTHON_VERSION} for building Godot, nothing gets installed")
	set(archive "${CMAKE_BINARY_DIR}/python.zip")
	file(DOWNLOAD "https://api.nuget.org/v3-flatcontainer/python/${PYTHON_VERSION}/python.${PYTHON_VERSION}.nupkg"
		"${archive}" EXPECTED_HASH SHA256=${PYTHON_SHA256} TLS_VERIFY ON)
	file(REMOVE_RECURSE "${CMAKE_SOURCE_DIR}/libraries/python")
	file(ARCHIVE_EXTRACT INPUT "${archive}" DESTINATION "${CMAKE_SOURCE_DIR}/libraries/python")
	file(REMOVE "${archive}")
	file(WRITE "${state}" "${PYTHON_VERSION}")
endfunction()

# Sets NAME_SOURCE_DIR. SOURCE_SUBDIR names a folder that does not exist: only download, the CMake files in it stay unused
macro(tribes_download name address commit)
	FetchContent_Declare(${name} GIT_REPOSITORY ${address} GIT_TAG ${commit} SOURCE_SUBDIR only-download)
	FetchContent_MakeAvailable(${name})
endmacro()
