import json
import os
import sys


def make_snippet(value: str, keyword: str, radius: int = 55) -> str:
    lower_value = value.lower()
    index = lower_value.find(keyword.lower())
    if index < 0:
        return value[: radius * 2]

    start = max(0, index - radius)
    end = min(len(value), index + len(keyword) + radius)
    prefix = "..." if start > 0 else ""
    suffix = "..." if end < len(value) else ""
    return prefix + value[start:end].replace("\r", " ").replace("\n", " ") + suffix


def searchable_fields(role: str) -> list[str]:
    fields = [
        "StudentName",
        "InstructorName",
        "AppealSummary",
        "ResolutionSought",
        "InstructorResponse",
    ]
    if role.lower() == "dean":
        fields.append("ChairResponse")
    return fields


def search(directory: str, keyword: str, role: str) -> list[dict[str, str]]:
    results: list[dict[str, str]] = []

    if not os.path.isdir(directory):
        return results

    for file_name in sorted(os.listdir(directory)):
        if not file_name.lower().endswith(".json"):
            continue

        file_path = os.path.join(directory, file_name)

        try:
            with open(file_path, "r", encoding="utf-8-sig") as appeal_file:
                appeal = json.load(appeal_file)
        except (OSError, json.JSONDecodeError):
            continue

        for field_name in searchable_fields(role):
            value = appeal.get(field_name, "")
            if not isinstance(value, str) or keyword.lower() not in value.lower():
                continue

            results.append(
                {
                    "caseId": str(appeal.get("CaseId", "")),
                    "student": str(appeal.get("StudentName", "")),
                    "file": file_name,
                    "location": field_name,
                    "snippet": make_snippet(value, keyword),
                }
            )

    return results


def main() -> int:
    if len(sys.argv) != 4:
        print("[]")
        return 0

    directory, keyword, role = sys.argv[1], sys.argv[2], sys.argv[3]
    print(json.dumps(search(directory, keyword, role), ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
