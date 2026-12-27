add_library(session STATIC match.cpp tick_clock.cpp)
target_link_libraries(session PUBLIC core)
set_target_properties(session PROPERTIES FOLDER intern)
