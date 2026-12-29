// The one FeatureScript reader used by every tool: comments, code fingerprint, top-level declarations.
import crypto from 'node:crypto';

const TOKEN = /"(?:\\[\s\S]|[^"\\])*"|\/\*[\s\S]*?\*\/|\/\/[^\r\n]*/g;
const blank = s => s.replace(/[^\r\n]/g, ' ');

/** Comments blanked out; line numbers, columns and strings kept. */
export const stripComments = s => s.replace(TOKEN, m => m[0] === '"' ? m : blank(m));

/** Comments and string contents blanked out, so brackets and keywords can be counted safely. */
export const mask = s => s.replace(TOKEN, m => m[0] === '"' ? '"' + blank(m.slice(1, -1)) + '"' : blank(m));

/** Hash of the code alone: comments and whitespace outside strings do not count. */
export function codeHash(source) {
  const code = source.replace(TOKEN, m => m[0] === '"' ? m : ' ')
    .replace(/"(?:\\[\s\S]|[^"\\])*"|\s+/g, m => m[0] === '"' ? m : ' ').replace(/ ?([^\w" ]) ?/g, (m, c) => m.includes('"') ? m : c).trim();
  return crypto.createHash('sha256').update(code).digest('hex').slice(0, 16);
}

/**
 * Top-level declarations: { kind, name, exported, params, returnsValue, values, start, line, end, doc }.
 * start includes a leading annotation; doc is the comment directly above it, or null. Offsets are into source.
 */
export function declarations(source) {
  const code = mask(source);
  const depthAt = new Int32Array(code.length + 1);
  for (let i = 0, d = 0; i < code.length; i++) {
    if ('}])'.includes(code[i])) d--;
    depthAt[i] = d;
    if ('{[('.includes(code[i])) d++;
  }
  const starts = [];
  const re = /\b(?:(annotation)\b|(export\s+)?(?:(function|predicate|type|enum|const)\s+(\w+)|(operator)\s*([^\s(\w]+)|(\w+::)?import\s*\(|FeatureScript\s))/g;
  let annotation = null;
  for (let m; (m = re.exec(code));) {
    if (depthAt[m.index]) continue;
    if (m[1]) { annotation = m.index; continue; }
    // "= function(" and similar are part of the declaration already found
    const before = code.slice(0, m.index).trimEnd().at(-1);
    if (before && !';}'.includes(before)) continue;
    starts.push({ start: annotation ?? m.index, at: m.index, kind: m[3] ?? m[5], name: m[4] ?? m[6], exported: !!m[2] });
    annotation = null;
  }
  return starts.flatMap((d, i) => {
    if (!d.kind) return [];
    const limit = starts[i + 1]?.start ?? code.length;
    const text = code.slice(d.at, limit);
    const end = d.at + Math.max(text.lastIndexOf('}'), text.lastIndexOf(';')) + 1;
    const body = code.slice(d.at, end);
    let kind = d.kind;
    if (kind === 'const') kind = /^[^=]*=\s*function\b/.test(body) ? 'function' : /^[^=]*=\s*define\w+\s*\(/.test(body) ? 'feature' : 'const';
    const params = [];
    if (['function', 'predicate', 'operator'].includes(kind)) {
      const open = body.indexOf('(');
      let close = open, n = 0;
      do { if (body[close] === '(') n++; if (body[close] === ')') n--; close++; } while (n && close < body.length);
      for (const p of body.slice(open + 1, close - 1).split(',')) { const [, name, type] = /(\w+)(?:\s+is\s+(\w+))?/.exec(p) ?? []; if (name) params.push({ name, type }); }
    }
    const values = kind === 'enum' ? [...body.slice(body.indexOf('{') + 1).replace(/annotation\s*\{[^}]*\}/g, m => ' '.repeat(m.length)).matchAll(/\b([A-Za-z_]\w*)\b/g)].map(m => m[1]) : [];
    const doc = /\/\*\*(?:(?!\*\/)[\s\S])*\*\/\s*$/.exec(source.slice(0, d.start))?.[0].trimEnd() ?? null;
    return [{ kind, name: d.name, exported: d.exported, params, values, start: d.start, end, doc,
      line: source.slice(0, d.at).split('\n').length,
      returnsValue: ['function', 'operator'].includes(kind) && /\breturn\s+[^;\s]/.test(body.replace(/\bfunction\s*\((?:[^{}]|\{[^{}]*\})*?\}/g, '')) }];
  });
}
