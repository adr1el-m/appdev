"""Refresh the existing GuroUP proxy after a Quick Tunnel restart."""
import json
from pathlib import Path
import re
import subprocess
import sys
from urllib.request import urlopen

root = Path(__file__).resolve().parent
proxy = root / "proxy"
state = root / "deployed-origin"
with (root / "tunnel.log").open("rb") as log:
    log.seek(max(0, log.seek(0, 2) - 131072))
    urls = re.findall(r"https://[a-z0-9-]+\.trycloudflare\.com\b", log.read().decode(errors="replace"))
if not urls or (state.exists() and state.read_text() == urls[-1]):
    sys.exit()
origin = urls[-1]
with urlopen(origin + "/api/health", timeout=12) as response:
    health = json.load(response)
if health.get("app") != "GuroUP" or health.get("status") != "ok":
    sys.exit("Origin failed the GuroUP health check")
project = json.loads((proxy / ".vercel/project.json").read_text())
if project["projectId"] != "prj_JYLAeixX0ZKgqPVhtPTLVLvOl7PQ":
    sys.exit("Unexpected Vercel project")
subprocess.run([sys.executable, root / "prepare_connected_host.py", origin, proxy], check=True)
subprocess.run(["vercel", "deploy", "--prod", "--yes", "--scope", "adriels-projects-4ef258d3"],
               cwd=proxy, check=True, timeout=180)
state.write_text(origin)
