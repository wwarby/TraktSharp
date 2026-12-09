import os, re, sys, json
ROOT = sys.argv[1]

def skip_string(s, i):
    q = s[i]; i += 1
    while i < len(s):
        c = s[i]
        if c == '\\': i += 2; continue
        if q == '`' and c == '$' and i+1 < len(s) and s[i+1] == '{':
            i = match(s, i+1) + 1; continue
        if c == q: return i + 1
        i += 1
    return i

def skip_comment(s, i):
    if s.startswith('//', i):
        j = s.find('\n', i); return len(s) if j < 0 else j
    if s.startswith('/*', i):
        j = s.find('*/', i); return len(s) if j < 0 else j + 2
    return i

OPEN = {'(': ')', '{': '}', '[': ']'}
def match(s, i):
    stack = [OPEN[s[i]]]; i += 1
    while i < len(s):
        c = s[i]
        if c in '"\'`': i = skip_string(s, i); continue
        if s.startswith('//', i) or s.startswith('/*', i): i = skip_comment(s, i); continue
        if c in OPEN: stack.append(OPEN[c])
        elif c in ')}]':
            stack.pop()
            if not stack: return i
        i += 1
    raise ValueError('unbalanced')

def split_top(s):
    """split content (without outer braces) by top-level commas"""
    parts, depth, i, start = [], 0, 0, 0
    while i < len(s):
        c = s[i]
        if c in '"\'`': i = skip_string(s, i); continue
        if s.startswith('//', i) or s.startswith('/*', i): i = skip_comment(s, i); continue
        if c in OPEN:
            i = match(s, i) + 1; continue
        if c == ',':
            parts.append(s[start:i]); start = i + 1
        i += 1
    parts.append(s[start:])
    return [p.strip() for p in parts if p.strip()]

def strip_comments(p):
    p = p.strip()
    while p.startswith('//') or p.startswith('/*'):
        p = p[skip_comment(p, 0):].strip()
    return p

files = {}
for dp, dn, fn in os.walk(ROOT):
    for f in fn:
        if f.endswith('.ts'):
            path = os.path.normpath(os.path.join(dp, f))
            files[path] = open(path).read()

def parse_file(path):
    s = files[path]
    consts, imports = {}, {}
    for m in re.finditer(r'import\s+(?:type\s+)?\{([^}]*)\}\s+from\s+[\'"]([^\'"]+)[\'"]', s):
        target = os.path.normpath(os.path.join(os.path.dirname(path), m.group(2)))
        for name in m.group(1).split(','):
            name = name.strip().replace('type ', '')
            if not name: continue
            if ' as ' in name: a, b = [x.strip() for x in name.split(' as ')]
            else: a = b = name
            imports[b] = (target, a)
    for m in re.finditer(r'^(?:export\s+)?const\s+(\w+)(?:\s*:[^=]+)?\s*=\s*', s, re.M):
        start = m.end()
        # find expression end: balanced until ';' at top level
        i = start
        while i < len(s):
            c = s[i]
            if c in '"\'`': i = skip_string(s, i); continue
            if c in OPEN: i = match(s, i) + 1; continue
            if c == ';': break
            i += 1
        consts[m.group(1)] = s[start:i].strip()
    return consts, imports

parsed = {p: parse_file(p) for p in files}

def resolve(name, path):
    consts, imports = parsed[path]
    if name in consts: return consts[name], path
    if name in imports:
        t, a = imports[name]
        if t in parsed: return resolve(a, t)
        if t + '.ts' in parsed: return resolve(a, t + '.ts')
        idx = os.path.join(t, 'index.ts')
        if idx in parsed: return resolve(a, idx)
    # re-exports
    raise KeyError(f'{name} in {path}')

def obj_entries(body):
    out = []
    for p in split_top(body):
        p = strip_comments(p)
        if p.startswith('...'):
            out.append(('...', p[3:].strip()))
        else:
            m = re.match(r'([\w\'"-]+)\s*:\s*(.*)$', p, re.S)
            if m: out.append((m.group(1).strip('\'"'), m.group(2).strip()))
            else: out.append((p, p))
    return out

routes = []
def auth_of(meta):
    m = re.search(r"authMetadata\(\s*'(\w+)'", meta or '')
    return m.group(1) if m else None

def walk_expr(expr, path, prefix, auth, keypath):
    expr = expr.strip()
    expr = re.sub(r'\s+as\s+unknown\s+as\s+\w+\s*$', '', expr).strip()
    if expr.startswith('builder.router'):
        i = expr.index('(')
        j = match(expr, i)
        args = split_top(expr[i+1:j])
        pp, a2 = '', auth
        if len(args) > 1:
            opts = dict(obj_entries(args[1][1:-1]))
            if 'pathPrefix' in opts: pp = opts['pathPrefix'].strip('\'"')
            a2 = auth_of(opts.get('metadata')) or auth
        walk_obj(args[0], path, prefix + pp, a2, keypath)
    elif expr.startswith('{'):
        walk_obj(expr, path, prefix, auth, keypath)
    elif re.match(r'^[\w.]+$', expr):
        e, p2 = resolve(expr, path)
        walk_expr(e, p2, prefix, auth, keypath)
    else:
        print('UNHANDLED', keypath, expr[:80], file=sys.stderr)

def walk_obj(obj, path, prefix, auth, keypath):
    ents = obj_entries(obj.strip()[1:-1])
    keys = dict(ents)
    if 'method' in keys and 'path' in keys:
        p = keys['path'].strip('\'"`')
        desc = keys.get('description', '')
        a = auth_of(keys.get('metadata')) or auth
        if '🔒' in desc: a = a or 'required'
        elif '🔓' in desc: a = a or 'optional'
        flags = ''.join(f for f, t in [('P', 'Pagination'), ('E', 'Extended'), ('V', 'VIP')] if t in desc[:200])
        summ = keys.get('summary', '').strip('\'"`')
        routes.append(dict(method=keys['method'].strip('\'"'), path=(prefix + p).rstrip('/') or '/', auth=a or '', key='.'.join(keypath), summary=summ, flags=flags))
        return
    for k, v in ents:
        if k == '...':
            e, p2 = resolve(v, path)
            walk_expr(e, p2, prefix, auth, keypath)
        elif k == v:
            e, p2 = resolve(v, path)
            walk_expr(e, p2, prefix, auth, keypath + [k])
        else:
            walk_expr(v, path, prefix, auth, keypath + [k])

top = os.path.join(ROOT, 'traktContract.ts')
e, p = resolve('traktContract', top)
walk_expr(e, p, '', None, [])
json.dump(routes, open(sys.argv[2], 'w'), indent=1, ensure_ascii=False)
for r in routes:
    print(f"{r['method']:6} {r['path']:70} {r['auth']:9} {r['flags']:3} {r['key']}")
