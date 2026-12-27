"""Builds and checks everything. Four cores, low priority.

python tools/check.py            all steps
python tools/check.py --format   brings all files into shape instead of only checking"""
import concurrent.futures
import glob
import os
import re
import shutil
import subprocess
import sys
import time

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BUILD = os.path.join(ROOT, "build", "check")
CORES = 4
LOW_PRIORITY = 0x00004000 if os.name == "nt" else 0  # BELOW_NORMAL_PRIORITY_CLASS
# Tools that CLion brings along. They only help out where the search path has none
CLION = os.path.join(os.environ.get("LOCALAPPDATA", ""), "Programs", "CLion")
MINGW = os.path.join(CLION, "bin", "mingw")
TIDY = os.path.join(CLION, "bin", "clang", "win", "x64", "bin", "clang-tidy.exe")

ENVIRONMENT = dict(os.environ)
ENVIRONMENT["PATH"] = os.pathsep.join([
    os.environ["PATH"],
    os.path.join(MINGW, "bin"),
    os.path.join(CLION, "bin", "ninja", "win", "x64"),
    os.path.join(CLION, "plugins", "cmake", "bin", "cmake", "win", "x64", "bin"),
    os.path.join(ROOT, "libraries", "clang-format"),
])


def tool(name):
    """Whole path of a program, None if there is none"""
    return shutil.which(name, path=ENVIRONMENT["PATH"])


def run(*command):
    """Return code and everything it printed"""
    done = subprocess.run(command, cwd=ROOT, env=ENVIRONMENT, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8",
                          errors="replace", creationflags=LOW_PRIORITY, shell=False)
    return done.returncode, done.stdout


def own_files(*folders, endings=(".h", ".cpp")):
    return sorted(path for folder in folders for path in glob.glob(os.path.join(ROOT, folder, "**", "*"), recursive=True) if path.endswith(endings))


def check_rules():
    code, text = run(sys.executable, os.path.join("tools", "check_rules_test.py"))
    if code:
        return code, text
    return run(sys.executable, os.path.join("tools", "check_rules.py"))


def check_form():
    if not tool("clang-format"):
        return 0, "skipped, clang-format is missing (pip install clang-format==23.1.8)"
    return run(tool("clang-format"), "--dry-run", "--Werror", *own_files("source", "tests"))


def build():
    if not tool("cmake"):
        return 1, "CMake is missing."
    if not os.path.exists(os.path.join(BUILD, "CMakeCache.txt")):
        # Without g++ CMake finds Visual Studio by itself
        how = ["-G", "Ninja", "-DCMAKE_BUILD_TYPE=Release", "-DCMAKE_CXX_COMPILER=g++"] if tool("g++") and tool("ninja") else []
        # Checking should not start to build Godot, that is up to the first build of the game
        library = os.path.join(ROOT, "libraries", "godot", "bin", "libgodot.dll")
        view = "ON" if os.path.exists(library) else "OFF"
        code, text = run(tool("cmake"), "-S", ROOT, "-B", BUILD, "-DTRIBES_BUILD_VIEW=" + view, *how)
        if code:
            return code, text
    code, text = run(tool("cmake"), "--build", BUILD, "--config", "Release", "--parallel", str(CORES))
    # Only what matters: every line with an error and the few after it
    lines = text.split("\n")
    wanted = {k for i, line in enumerate(lines) if re.search(r"error( C\d+| LNK\d+)?:|undefined reference", line) for k in range(i, i + 4)}
    return code, ("\n".join(lines[i] for i in sorted(wanted) if i < len(lines)) or text[-3000:]) if code else ""


def test():
    return run(tool("ctest"), "--test-dir", BUILD, "-C", "Release", "--output-on-failure")


def look_closely():
    """clang-tidy, several files at once. It has to be told where the library of the other compiler lies"""
    if not os.path.exists(TIDY) or not os.path.exists(os.path.join(BUILD, "compile_commands.json")):
        return 0, "skipped, needs the tools of CLion"
    version = os.path.basename(glob.glob(os.path.join(MINGW, "lib", "gcc", "x86_64-w64-mingw32", "*"))[0])
    library = os.path.join(MINGW, "lib", "gcc", "x86_64-w64-mingw32", version, "include", "c++")
    if not os.path.isdir(library):
        library = os.path.join(MINGW, "include", "c++", version)
    extra = ["--extra-arg-before=--target=x86_64-w64-windows-gnu", "--extra-arg=-Wno-unused-command-line-argument"]
    for folder in (library, os.path.join(library, "x86_64-w64-mingw32"), os.path.join(MINGW, "x86_64-w64-mingw32", "include")):
        extra.append("--extra-arg=-isystem" + folder)
    # CLion ships clang without its own small headers, those of the other compiler do as well
    extra.append("--extra-arg=-idirafter" + os.path.join(MINGW, "lib", "gcc", "x86_64-w64-mingw32", version, "include"))
    with concurrent.futures.ThreadPoolExecutor(CORES) as pool:
        results = list(pool.map(lambda path: run(TIDY, "-p", BUILD, "--quiet", *extra, path), own_files("source", endings=(".cpp",))))
    return max(code for code, _ in results), "\n".join(text for code, text in results if code)


STEPS = [("Rules", check_rules), ("Format", check_form), ("Build", build), ("Tests", test), ("clang-tidy", look_closely)]


def main():
    if "--format" in sys.argv:
        code, text = run(tool("clang-format"), "-i", *own_files("source", "tests"))
        print(text or "All files are formatted.")
        return code
    failed = 0
    for name, step in STEPS:
        start = time.time()
        code, text = step()
        print(f"{'ok    ' if code == 0 else 'FAILED'} {name} ({time.time() - start:.1f} s)", flush=True)
        if code == 0 and text.startswith("skipped"):
            print("       " + text)
        if code:
            print(text.strip()[:6000])
            failed += 1
            if step is build:
                break  # everything after it needs the finished program
    print("All good." if not failed else f"{failed} steps failed.")
    return 1 if failed else 0


sys.exit(main())
