tribes_download(doctest_code https://github.com/doctest/doctest.git ${DOCTEST_COMMIT})
add_executable(Tests
	main.cpp
	core/chance/random_test.cpp
	core/support/checksum_test.cpp
	core/world/world_test.cpp
	session/match_test.cpp
	session/tick_clock_test.cpp
	support/recording.cpp
	support/recording_test.cpp)
target_link_libraries(Tests PRIVATE session)
target_include_directories(Tests PRIVATE ${CMAKE_CURRENT_SOURCE_DIR})
target_compile_definitions(Tests PRIVATE TRIBES_RECORDINGS="${CMAKE_CURRENT_SOURCE_DIR}/recordings")
target_include_directories(Tests SYSTEM PRIVATE ${doctest_code_SOURCE_DIR}/doctest)
add_test(NAME Tests COMMAND Tests)
