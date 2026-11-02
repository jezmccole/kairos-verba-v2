"""Negative checks for false assurance and broken traceability."""
import copy
import json
import unittest
from pathlib import Path
from check_clinical_safety import validate


class SafetyCheckerTests(unittest.TestCase):
    def setUp(self):
        root = Path(__file__).resolve().parents[1]
        self.data = json.loads((root / "docs/safety/hazard-register.json").read_text())

    def test_draft_allows_explicitly_unassessed_risks(self):
        self.assertEqual(validate(self.data), [])

    def test_duplicate_hazard_is_rejected(self):
        self.data["hazards"].append(copy.deepcopy(self.data["hazards"][0]))
        self.assertTrue(validate(self.data))

    def test_unknown_is_not_zero_risk(self):
        self.data["hazards"][0]["initial"]["score"] = 0
        self.assertTrue(validate(self.data))

    def test_unproved_control_cannot_be_verified(self):
        self.data["controls"][0]["status"] = "verified"
        self.assertTrue(validate(self.data))

    def test_unassessed_risk_cannot_be_accepted(self):
        self.data["hazards"][0]["acceptance"]["decision"] = "accepted"
        self.assertTrue(validate(self.data))

    def test_broken_control_link_is_rejected(self):
        self.data["hazards"][0]["control_ids"] = ["C999"]
        self.assertTrue(validate(self.data))

    def test_incorrect_matrix_result_is_rejected(self):
        self.data["hazards"][0]["initial"] = dict(severity=5, likelihood=4, score=4, band="P1", rationale="Synthetic invalid score")
        self.assertTrue(validate(self.data))


if __name__ == "__main__":
    unittest.main()
