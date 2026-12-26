"""Convenience CLI for isolated Chrome/CDP mockup rendering."""
from pathlib import Path
import subprocess
import sys
raise SystemExit(subprocess.call(['node',str(Path(__file__).with_suffix('.mjs')),*sys.argv[1:]]))
