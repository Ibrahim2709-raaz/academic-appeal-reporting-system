import importlib.util
import json
import tempfile
import unittest
from pathlib import Path


REPOSITORY_ROOT = Path(__file__).resolve().parents[2]
SCRIPT_PATH = REPOSITORY_ROOT / "WinFormsApp1" / "Python" / "script.py"
SPEC = importlib.util.spec_from_file_location("appeal_search", SCRIPT_PATH)
if SPEC is None or SPEC.loader is None:
    raise RuntimeError(f"Unable to load search module from {SCRIPT_PATH}")

appeal_search = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(appeal_search)


class SearchTests(unittest.TestCase):
    def write_case(self, directory: str, file_name: str, **overrides: str) -> None:
        case = {
            "CaseId": "CASE1001",
            "StudentName": "Jordan Student",
            "InstructorName": "Morgan Instructor",
            "AppealSummary": "The student questions the grading rubric.",
            "ResolutionSought": "An independent grading review is requested.",
            "InstructorResponse": "The rubric was explained during a meeting.",
            "ChairResponse": "The chair recommends a second review.",
            "DeanResponse": "",
        }
        case.update(overrides)

        path = Path(directory) / file_name
        path.write_text(json.dumps(case), encoding="utf-8")

    def test_search_is_case_insensitive_and_reports_locations(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            self.write_case(directory, "case.json")

            results = appeal_search.search(directory, "GRADING", "Chair")

            self.assertEqual(2, len(results))
            self.assertEqual(
                {"AppealSummary", "ResolutionSought"},
                {result["location"] for result in results},
            )

    def test_search_includes_student_and_instructor_names(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            self.write_case(directory, "case.json")

            student_results = appeal_search.search(directory, "jordan", "Chair")
            instructor_results = appeal_search.search(directory, "morgan", "Dean")

            self.assertEqual("StudentName", student_results[0]["location"])
            self.assertEqual("InstructorName", instructor_results[0]["location"])

    def test_chair_cannot_search_chair_response(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            self.write_case(directory, "case.json")

            results = appeal_search.search(directory, "second review", "Chair")

            self.assertEqual([], results)

    def test_dean_can_search_chair_response(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            self.write_case(directory, "case.json")

            results = appeal_search.search(directory, "second review", "Dean")

            self.assertEqual(1, len(results))
            self.assertEqual("ChairResponse", results[0]["location"])

    def test_invalid_json_is_ignored(self) -> None:
        with tempfile.TemporaryDirectory() as directory:
            Path(directory, "broken.json").write_text("not valid json", encoding="utf-8")
            self.write_case(directory, "valid.json")

            results = appeal_search.search(directory, "jordan", "Chair")

            self.assertEqual(1, len(results))
            self.assertEqual("valid.json", results[0]["file"])


if __name__ == "__main__":
    unittest.main()
