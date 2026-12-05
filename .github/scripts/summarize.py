"""Turn a test results file into a short Markdown summary for the Actions page.

Students: you do not need to change this file.
"""
import os
import sys
import xml.etree.ElementTree as ET

lab, path = sys.argv[1], sys.argv[2]
print(f"## {lab}")

if not os.path.exists(path):
    print("No test results. The code probably did not build: open the **Build** step to see the error.")
    sys.exit(0)

ns = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
root = ET.parse(path).getroot()

def short_name(full):
    """'Lab01.Tests.PartATests.A1_Shipping(orderTotal: 1.5)' -> 'A1_Shipping(orderTotal: 1.5)'."""
    head, paren, args = full.partition("(")
    return head.split(".")[-1] + paren + args


def part_of(name):
    """Tests are named A1_..., B2_... so the first letter gives the Part."""
    letter = name[:1]
    return f"Part {letter}" if letter in "AB" and name[1:2].isdigit() else "Other"


totals = {}
failed = []
for result in root.iterfind(".//t:UnitTestResult", ns):
    name = short_name(result.get("testName", ""))
    part = part_of(name)
    passed, total = totals.get(part, (0, 0))
    ok = result.get("outcome") == "Passed"
    totals[part] = (passed + (1 if ok else 0), total + 1)
    if not ok:
        failed.append((part, name.partition("(")[0]))

print("| Part | Passed |")
print("|---|---|")
for part in sorted(totals):
    passed, total = totals[part]
    mark = "✅" if passed == total else "❌"
    print(f"| {part} | {mark} {passed} of {total} |")

if failed:
    print("\n**Not passing yet:**\n")
    counts = {}
    for item in failed:
        counts[item] = counts.get(item, 0) + 1
    for (part, name), n in sorted(counts.items()):
        cases = f" ({n} cases)" if n > 1 else ""
        print(f"- {part}: `{name}`{cases}")
else:
    print("\nAll checks pass. Remember: Part B is also graded by hand with the rubric.")
