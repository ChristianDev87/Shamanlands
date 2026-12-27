add_library(core STATIC chance/random.cpp support/check.cpp support/checksum.cpp world/world.cpp)
target_link_libraries(core PUBLIC rules)
set_target_properties(core PROPERTIES FOLDER intern)
