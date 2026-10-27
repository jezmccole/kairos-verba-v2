"""Structural traceability checks only; never a clinical safety approval."""
import json
import os
import re
import sys
from pathlib import Path


def validate(register):
    errors = []
    hazards = register.get("hazards", [])
    controls = register.get("controls", [])
    evidence = register.get("evidence", [])
    hids = [h.get("id") for h in hazards]
    cids = [c.get("id") for c in controls]
    eids = [e.get("id") for e in evidence]
    for ids, pattern, kind in ((hids, r"H\d{3}", "hazard"),
                               (cids, r"C\d{3}", "control"),
                               (eids, r"E\d{3}", "evidence")):
        if len(ids) != len(set(ids)):
            errors.append("Duplicate " + kind + " IDs")
        if any(not isinstance(i, str) or not re.fullmatch(pattern, i) for i in ids):
            errors.append("Invalid " + kind + " ID")
    top = register.get("top_three", [])
    if len(top) != 3 or len(set(top)) != 3 or not set(top) <= set(hids):
        errors.append("Top three must contain exactly three distinct known hazards")
    for h in hazards:
        hid = h.get("id", "?")
        for field in ("title", "cause", "harm", "lifecycle", "owner_role",
                      "deployment_control", "review_due"):
            if not h.get(field):
                errors.append(hid + " missing " + field)
        if not h.get("control_ids") or not set(h["control_ids"]) <= set(cids):
            errors.append(hid + " has missing/unknown controls")
        if not h.get("test_ids") or not all(re.fullmatch(r"AT\d{2}", t) for t in h["test_ids"]):
            errors.append(hid + " has missing/invalid test IDs")
        if not set(h.get("evidence_ids", [])) <= set(eids):
            errors.append(hid + " has unknown evidence")
        for stage in ("initial", "residual"):
            risk = h.get(stage, {})
            s, l, score = (risk.get(k) for k in ("severity", "likelihood", "score"))
            if s is None or l is None:
                if any(v is not None for v in (s, l, score)) or risk.get("band") != "not_assessed":
                    errors.append(hid + " incomplete/unknown risk must stay not_assessed")
            elif not (type(s) is int and type(l) is int and 1 <= s <= 5 and 1 <= l <= 5):
                errors.append(hid + " invalid severity/likelihood")
            else:
                expected = s * l
                band = "P1" if expected <= 4 else "P2" if expected <= 9 else "P3" if expected <= 14 else "P4"
                if score != expected or risk.get("band") != band:
                    errors.append(hid + " risk score/band inconsistent with proposed matrix")
            if not risk.get("rationale"):
                errors.append(hid + " missing " + stage + " rationale")
        acceptance = h.get("acceptance", {})
        if acceptance.get("decision") == "accepted":
            if any(h.get(stage, {}).get("score") is None for stage in ("initial", "residual")):
                errors.append(hid + " acceptance without assessment")
            if not all(acceptance.get(k) for k in ("reviewer", "date", "rationale")) or not h.get("evidence_ids"):
                errors.append(hid + " acceptance missing review/evidence")
    for c in controls:
        cid = c.get("id", "?")
        if not c.get("hazard_ids") or not set(c["hazard_ids"]) <= set(hids):
            errors.append(cid + " has unknown/missing hazard links")
        for field in ("verification_evidence_ids", "effectiveness_evidence_ids"):
            if not set(c.get(field, [])) <= set(eids):
                errors.append(cid + " has unknown evidence")
        if c.get("status") not in ("proposed", "implemented", "verified", "effectiveness_reviewed"):
            errors.append(cid + " invalid control status")
        if c.get("status") != "proposed" and not c.get("implementation_refs"):
            errors.append(cid + " missing implementation reference")
        if c.get("status") in ("verified", "effectiveness_reviewed") and not c.get("verification_evidence_ids"):
            errors.append(cid + " verification claimed without evidence")
        if c.get("status") == "effectiveness_reviewed" and not c.get("effectiveness_evidence_ids"):
            errors.append(cid + " effectiveness claimed without evidence")
    for h in hazards:
        for cid in h.get("control_ids", []):
            match = next((c for c in controls if c.get("id") == cid), None)
            if match and h.get("id") not in match.get("hazard_ids", []):
                errors.append(h["id"] + " control link is not bidirectional")
    return errors


def main():
    root = Path(__file__).resolve().parents[1]
    data = json.loads((root / "docs/safety/hazard-register.json").read_text(encoding="utf-8"))
    errors = validate(data)
    log = (root / "docs/safety/HAZARD-LOG.md").read_text(encoding="utf-8")
    mirror = (root / "docs/safety/dcb0160/HAZARD-LOG-TEMPLATE.md").read_text(encoding="utf-8")
    top = (root / "docs/safety/TOP-THREE-HAZARDS.md").read_text(encoding="utf-8")
    for hazard in data["hazards"]:
        if hazard["id"] not in log or hazard["id"] not in mirror:
            errors.append(hazard["id"] + " missing from readable or deployment log")
    for hid in data["top_three"]:
        if hid not in top or hid not in mirror:
            errors.append(hid + " top-three mirror missing")
    for control in data["controls"]:
        if control["id"] not in log or control["id"] not in mirror:
            errors.append(control["id"] + " missing from readable or deployment log")
    event_path = os.environ.get("GITHUB_EVENT_PATH")
    if os.environ.get("GITHUB_EVENT_NAME") == "pull_request" and event_path:
        body = json.loads(Path(event_path).read_text())["pull_request"].get("body") or ""
        if "## Clinical safety assessment" not in body or not re.search(r"^Safety impact: (affected|none)\s*$", body, re.M):
            errors.append("PR must contain completed clinical safety assessment and Safety impact: affected or none")
        if not re.search(r"^Rationale:\s*\S", body, re.M):
            errors.append("PR safety rationale missing")
        for hid in set(re.findall(r"\bH\d{3}\b", body)):
            if hid not in {h["id"] for h in data["hazards"]}:
                errors.append("PR references unknown hazard " + hid)
    if errors:
        print("\n".join(errors))
        return 1
    print("Safety traceability structure passed; risks may remain unassessed. Not clinical approval.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
