"""Lists every key in Trakt's API contracts (request and response schemas, plus route definitions) (zod, in trakt/trakt-api).

Usage: python3 extract_fields.py <trakt-api>/projects/api/src/contracts > fields.txt
"""
import os
import re
import sys

root = sys.argv[1]
key = re.compile(r"(?:^\s+|[{,]\s*)'?([A-Za-z0-9_]+)'?\??:\s", re.M)
fields = set()
for dirpath, _, files in os.walk(root):
    for name in files:
        if name.endswith('.ts') and not name.endswith('.test.ts'):
            with open(os.path.join(dirpath, name), encoding='utf-8') as f:
                fields.update(key.findall(f.read()))

print('# JSON field names from Trakt\'s official API schemas (github.com/trakt/trakt-api). Regenerate with tools/contracts/update.sh.')
print('\n'.join(sorted(fields)))
