"""Generate the Vercel proxy configuration for the running GuroUP origin."""
import argparse
import json
from pathlib import Path
from urllib.parse import urlsplit

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("origin", help="Public HTTPS address of the running .NET application")
parser.add_argument("output", type=Path, help="Vercel deployment directory")
args = parser.parse_args()
origin = urlsplit(args.origin)
if origin.scheme != "https" or not origin.hostname or origin.username or origin.password or origin.query or origin.fragment or origin.path not in ("", "/"):
    parser.error("Provide a public HTTPS origin with no credentials, path, query, or fragment.")
args.output.mkdir(parents=True, exist_ok=True)
routes = [
    {"src": "/resources", "status": 307, "headers": {"Location": "/staffroom#resources"}},
    {"src": "/forums", "status": 307, "headers": {"Location": "/staffroom#forum"}},
    {"src": "/map", "status": 307, "headers": {"Location": "/staffroom#map"}},
    {"src": "/(.*)", "dest": args.origin.rstrip("/") + "/$1"},
]
(args.output / "vercel.json").write_text(json.dumps({"routes": routes}, indent=2) + "\n")
print("Wrote proxy configuration. Deploy this directory to the existing GuroUP project.")
