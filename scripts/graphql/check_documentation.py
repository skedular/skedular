#!/usr/bin/env python3
"""Invoke the GraphQL SDL documentation checker shipped with this repository."""
import os
import pathlib
import shutil
import sys

ROOT = pathlib.Path(__file__).resolve().parents[2]
NODE = shutil.which("node")
if NODE is None:
    print("GraphQL documentation checker requires Node.js.", file=sys.stderr)
    raise SystemExit(2)
checker = ROOT / "scripts/graphql/check_documentation.js"
os.execv(NODE, [NODE, str(checker), *sys.argv[1:]])
