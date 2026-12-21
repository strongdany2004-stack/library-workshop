"""Verify and summarize the Cobertura report for Library.Lending."""
import argparse
from pathlib import Path
from xml.etree import ElementTree as xml


def read_summary(path):
    reports = sorted(Path(path).rglob("coverage.cobertura.xml"))
    if len(reports) != 1:
        raise ValueError(f"Expected one Cobertura report in {path}, found {len(reports)}")
    result = xml.parse(reports[0]).getroot()
    if not any(package.get("name") == "Library.Lending" for package in result.findall(".//package")):
        raise ValueError("Library.Lending is missing from the report")
    return tuple(int(result.attrib[name]) for name in (
        "lines-covered", "lines-valid", "branches-covered", "branches-valid"
    ))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("directory")
    parser.add_argument("--require-full", action="store_true")
    args = parser.parse_args()
    lines, total_lines, branches, total_branches = read_summary(args.directory)
    if total_lines <= 0 or total_branches <= 0:
        raise SystemExit("Coverage is empty")
    print(f"Lines: {lines}/{total_lines} ({lines / total_lines:.2%})")
    print(f"Branches: {branches}/{total_branches} ({branches / total_branches:.2%})")
    if args.require_full and (lines != total_lines or branches != total_branches):
        raise SystemExit("Coverage of Library.Lending is below 100%")
