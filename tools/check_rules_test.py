"""Does the checker find what it is supposed to find? Every rule gets a wrong and, where it matters, a right example."""
import unittest

from check_rules import violations_in

HEADER = "#pragma once\n\n"


def reasons(path, code):
    return " | ".join(reason for _, reason in violations_in(path, code))


class CheckRulesTest(unittest.TestCase):
    def test_core_stays_free_of_godot_and_upper_layers(self):
        self.assertIn("Godot in core", reasons("source/core/a/a.cpp", "#include <godot_cpp/classes/node.hpp>\n"))
        self.assertIn("core must not use session", reasons("source/core/a/a.cpp", '#include "session/match.h"\n'))
        self.assertIn("view must not use original", reasons("source/view/a.cpp", '#include "original/map.h"\n'))
        self.assertEqual("", reasons("source/view/a.cpp", '#include "session/match.h"\n'))

    def test_includes_name_the_whole_way(self):
        self.assertIn("whole path", reasons("source/core/a/a.cpp", '#include "a.h"\n'))

    def test_core_is_deterministic(self):
        for line in ("double speed = 1;", "std::unordered_map<int, int> places;", "#include <chrono>", "#include <random>",
                     "#include <thread>"):
            self.assertNotEqual("", reasons("source/core/a/a.cpp", line + "\n"), line)
        self.assertEqual("", reasons("source/view/a.cpp", "double speed = 1;\n"))

    def test_no_memory_by_hand_and_no_exceptions(self):
        for line in ("auto *boat = new Boat;", "delete boat;", "throw 1;", "std::shared_ptr<Boat> boat;", "using namespace std;"):
            self.assertNotEqual("", reasons("source/session/a.cpp", line + "\n"), line)
        self.assertEqual("", reasons("source/view/a.cpp", "add_child(memnew(godot::Label));\n"))
        self.assertEqual("", reasons("source/session/a.cpp", "Match(const Match &) = delete;\n"))

    def test_words_in_comments_and_texts_do_not_count(self):
        self.assertEqual("", reasons("source/core/a/a.cpp", '// a new float\nconst char *text = "new double";\n'))

    def test_classes_are_described_and_final(self):
        self.assertIn("no description", reasons("source/core/a/boat.h", HEADER + "class Boat final {\n};\n"))
        self.assertIn("neither final", reasons("source/core/a/boat.h", HEADER + "/// Floats.\nclass Boat {\n};\n"))
        contract = HEADER + "/// Needs water.\nclass BoatWorld {\n\tvirtual bool is_water() const = 0;\n};\n"
        self.assertEqual("", reasons("source/core/a/boat_world.h", contract))

    def test_file_is_named_after_its_class(self):
        self.assertIn("named like the file", reasons("source/core/a/ship.h", HEADER + "/// Floats.\nclass Boat final {\n};\n"))

    def test_classes_known_to_godot_have_a_prefix(self):
        self.assertIn("start with Tribes", reasons("source/view/a.cpp", "\tGDCLASS(GameView, godot::Node)\n"))
        self.assertEqual("", reasons("source/view/a.cpp", "\tGDCLASS(TribesGame, godot::Node)\n"))

    def test_no_paths_of_one_computer(self):
        self.assertIn("path of one", reasons("docs/a.md", "lies in D:\\Games\n"))
        self.assertIn("path of one", reasons("CMakeLists.txt", 'set(A "C:/Tools")\n'))
        self.assertEqual("", reasons("docs/a.md", "see https://example.org and source/core\n"))

    def test_form(self):
        self.assertIn("lines, at most", reasons("source/core/a/a.cpp", "int a;\n" * 401))
        self.assertIn("pragma", reasons("source/core/a/a.h", "int a();\n"))
        self.assertIn("TODO", reasons("source/core/a/a.cpp", "// TODO later\n"))
        self.assertEqual("", reasons("source/core/a/a.cpp", "// TODO(U12) later\n"))
        self.assertIn("commented-out", reasons("source/core/a/a.cpp", "// boat.sink();\n"))
        self.assertIn("long dash", reasons("docs/a.md", "one \u2013 two\n"))


if __name__ == "__main__":
    unittest.main()
