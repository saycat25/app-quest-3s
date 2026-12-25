#!/usr/bin/env python3
"""Static structure checks for the App Quest 3S repository.

This does not compile Unity C# code or validate a Quest runtime build.
"""
from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "UnityProject"

required_files = [
    PROJECT / "Packages" / "manifest.json",
    PROJECT / "ProjectSettings" / "ProjectVersion.txt",
    PROJECT / "Assets" / "App" / "Scripts" / "QuestApp.Runtime.asmdef",
    PROJECT / "Assets" / "App" / "Scripts" / "AppBootstrap.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "XR" / "WorldUiRaycaster.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "UI" / "WorldButton.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "Modules" / "AppModuleCatalog.cs",
    PROJECT / "Assets" / "App" / "Editor" / "StarterSceneBuilder.cs",
    PROJECT / "docs" / "UNITY_SETUP.md",
]

missing = [str(path.relative_to(ROOT)) for path in required_files if not path.is_file()]
if missing:
    raise SystemExit("Missing required project files:\n- " + "\n- ".join(missing))

manifest_path = PROJECT / "Packages" / "manifest.json"
try:
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
except json.JSONDecodeError as exc:
    raise SystemExit(f"Invalid Unity package manifest: {exc}") from exc

dependencies = manifest.get("dependencies", {})
for package in ("com.unity.inputsystem", "com.unity.xr.management", "com.unity.xr.openxr"):
    if package not in dependencies:
        raise SystemExit(f"Missing required Unity dependency: {package}")

version_text = (PROJECT / "ProjectSettings" / "ProjectVersion.txt").read_text(encoding="utf-8")
if "m_EditorVersion:" not in version_text:
    raise SystemExit("ProjectVersion.txt does not declare an Editor version.")

print("Static project validation passed.")
print("Note: C# compilation, OpenXR configuration, APK creation and Quest 3S runtime tests remain separate checks.")
