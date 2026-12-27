"""Checks the rules of this code that neither compiler, clang-tidy nor clang-format knows.

python tools/check_rules.py    prints every violation and ends with 1 if there is one"""
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SKIPPED = {"build", "libraries", ".git", ".idea", ".godot", "bin", "__pycache__"}
CODE = (".h", ".cpp")
TEXT = CODE + (".md", ".py", ".cmd", ".txt", ".json", ".gdshader", ".gdshaderinc", ".godot", ".gdextension")
LONGEST_FILE = 400

# Which layer may use which others
LAYERS = {
    "core": {"core"},
    "original": {"original"},
    "session": {"session", "core", "original"},
    "view": {"view", "session", "core"},
    "app": {"app", "view"},
}

FOREIGN_LANGUAGES = {".gd": "GDScript", ".cs": "C#", ".rs": "Rust", ".lua": "Lua", ".tscn": "A scene file"}
# Endings of the files of the original game
ORIGINAL_FILES = {".dat", ".ani", ".wad", ".spr", ".sdt", ".pal", ".hdr", ".lev"}

# Pattern, where it is forbidden, what to say. `source` stands for all layers
FORBIDDEN = [
    (r"\b(float|double)\b", "core", "floating point in the core, results would differ between computers"),
    (r"\bunordered_\w+", "core", "the order of unordered_ containers is not defined"),
    (r"\bstd::chrono\b|<chrono>|<ctime>|\btime\(", "core", "clock in the core, time is counted in ticks"),
    (r"<random>|\bs?rand\(", "core", "random numbers only from Random"),
    (r"<(thread|mutex|atomic|future|condition_variable)>", "core", "threads in the core"),
    (r"\bnew\b|\bdelete\b(?!;)|\bmalloc\(|\bfree\(", "source", "manual memory, use a value or std::unique_ptr"),
    (r"\bshared_ptr\b", "source", "std::shared_ptr only with a good reason"),
    (r"\bthrow\b|\btry\b|\bcatch\b", "source", "no exceptions here, use std::expected"),
    (r"\busing\s+namespace\b", "source", "using namespace"),
]


def without_comments_and_texts(code):
    """The same number of lines, but comments and texts are empty"""
    def blank(match):
        found = match.group(0)
        return "\n" * found.count("\n") if found.startswith("/") else '""'
    return re.sub(r'//[^\n]*|/\*.*?\*/|"(?:\\.|[^"\\\n])*"', blank, code, flags=re.S)


def layer_of(path):
    parts = path.split("/")
    return parts[1] if len(parts) > 2 and parts[0] == "source" else None


def check_layers(path, code):
    layer = layer_of(path)
    if layer is None:
        return
    if layer not in LAYERS:
        yield 1, f"unknown layer source/{layer}"
        return
    for number, line in enumerate(code.split("\n"), 1):
        found = re.match(r'\s*#include\s+["<]([^">]+)[">]', line)
        if not found:
            continue
        target = found.group(1)
        first = target.split("/")[0]
        if first == "godot_cpp" and layer not in ("view", "app"):
            yield number, f"Godot in {layer}, only view and app may use it"
        elif first in LAYERS and first not in LAYERS[layer]:
            yield number, f"{layer} must not use {first}"
        elif f'"{target}"' in line and first not in LAYERS:
            yield number, f'"{target}" needs the whole path starting at source'


def check_forbidden(path, code):
    layer = layer_of(path)
    if layer is None:
        return
    includes = [line if line.lstrip().startswith("#include") else "" for line in code.split("\n")]
    bare = without_comments_and_texts(code).split("\n")
    for number, (line, include) in enumerate(zip(bare, includes), 1):
        for pattern, where, reason in FORBIDDEN:
            if where in ("source", layer) and re.search(pattern, include or line) and "= delete" not in line:
                yield number, reason


def check_classes(path, code):
    """Every class has a description and is final unless it is a contract"""
    lines = code.split("\n")
    for number, line in enumerate(lines, 1):
        found = re.match(r"\s*(class|struct|enum class)\s+(\w+)([^;]*)\{\s*(\}\s*;)?$", line)
        if not found:
            continue
        before = lines[number - 2].strip() if number > 1 else ""
        if not before.startswith("///"):
            yield number, f"{found.group(2)} has no description (///)"
        body = code.split(line, 1)[1].split("\n};", 1)[0]
        if found.group(1) == "class" and "final" not in found.group(3) and "= 0;" not in body:
            yield number, f"{found.group(2)} is neither final nor an interface"


def check_file_name(path, code):
    """A class lives in the file with its name"""
    if not path.endswith(".h") or layer_of(path) is None:
        return
    classes = re.findall(r"^(?:class|struct|enum class)\s+(\w+)[^;\n]*\{", code, flags=re.M)
    expected = os.path.basename(path)[:-2].replace("_", "")
    if classes and expected not in [name.lower() for name in classes]:
        yield 1, f"no class is named like the file: {', '.join(classes)}"


def check_godot_names(path, code):
    """Godot does not know the namespaces here, its editor already has a class GameView for example"""
    for number, line in enumerate(code.split("\n"), 1):
        found = re.match(r"\s*GDCLASS\((\w+)", line)
        if found and not found.group(1).startswith("Tribes"):
            yield number, f"{found.group(1)} is registered with Godot and must start with Tribes"


def check_text(path, code):
    if "\u2013" in code or "\u2014" in code:
        for number, line in enumerate(code.split("\n"), 1):
            if "\u2013" in line or "\u2014" in line:
                yield number, "long dash"
    for number, line in enumerate(code.split("\n"), 1):
        if re.search(r"(?<![A-Za-z])[A-Z]:[\\/](?![\\/])\w", line) and not path.endswith("_test.py"):
            yield number, "path of one particular computer"
    if path.endswith(CODE):
        lines = code.split("\n")
        if len(lines) - 1 > LONGEST_FILE:
            yield len(lines), f"{len(lines) - 1} lines, at most {LONGEST_FILE}"
        if path.endswith(".h") and not code.startswith("#pragma once"):
            yield 1, "#pragma once is missing at the top"
        for number, line in enumerate(lines, 1):
            if re.search(r"\b(TODO|FIXME)\b(?!\(U\d+\))", line):
                yield number, "TODO without a step number, write TODO(U12)"
            if re.match(r"\s*//(?!/).*[;{]\s*$", line):
                yield number, "commented-out code"


def violations_in(path, code):
    """All violations of one file: line and reason. `path` counts from the project folder, with /"""
    checks = [check_text]
    if path.endswith(CODE):
        checks += [check_layers, check_forbidden, check_file_name, check_godot_names]
        if path.startswith("source/"):
            checks.append(check_classes)
    for check in checks:
        yield from check(path, code)


def all_files():
    for folder, folders, names in os.walk(ROOT):
        folders[:] = [name for name in folders if name not in SKIPPED and not name.startswith("cmake-build")]
        for name in names:
            yield os.path.relpath(os.path.join(folder, name), ROOT).replace("\\", "/")


def main():
    count = 0
    for path in sorted(all_files()):
        ending = os.path.splitext(path)[1].lower()
        found = []
        if ending in FOREIGN_LANGUAGES:
            found.append((1, f"{FOREIGN_LANGUAGES[ending]} does not belong in this project"))
        if ending in ORIGINAL_FILES:
            found.append((1, "file of the original game, it must not be here"))
        if ending in TEXT or os.path.basename(path).startswith(".clang"):
            with open(os.path.join(ROOT, path), encoding="utf-8") as file:
                found += violations_in(path, file.read())
        for line, reason in found:
            print(f"{path}:{line}: {reason}")
        count += len(found)
    print(f"Rules: {count} violations" if count else "Rules: ok")
    return 1 if count else 0


if __name__ == "__main__":
    sys.exit(main())
