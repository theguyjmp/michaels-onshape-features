// The comment format of features/intersect-views, as checks. The written version is CONVENTIONS.md.
// Onshape's doc comment parser is picky: only the exact shapes used in that feature are allowed.
import { declarations, stripComments } from './featurescript.mjs';

const DOCUMENTED = new Set(['function', 'predicate', 'operator', 'type', 'enum']);
const isListed = p => p.type !== 'Context' && !['context', 'id'].includes(p.name);
const INTERNAL = 'INTENDED FOR INTERNAL USE ONLY';
const LOWER = { Query: 'query', Map: 'map', String: 'string', Boolean: 'boolean', Array: 'array', Number: 'number', Length: 'length', Angle: 'angle' };

const SENTENCE = '[^{}@]*[^{}@\\s]';
const PARAM = new RegExp(`^ \\* @param (\\w+)(?: \\{\\w+\\})? : ${SENTENCE}$`);
const RETURN = new RegExp(`^ \\* @return \\{\\w+\\} : ${SENTENCE}$`);
const FIELD = new RegExp(`^ \\* {14}@field \\w+ \\{\\w+\\} : ${SENTENCE}$`);
const VALUE = new RegExp(`^ \\* @value (\\w+) : ${SENTENCE}$`);

const dedent = doc => doc.split('\n').map((l, i) => i ? l.trim().replace(/^\*/, ' *') : l.trim());

/** Fixes what has one right answer: type capitals, @returns, field indent, closing mark. */
export function normalizeDocs(source) {
  return source.replace(/"(?:\\[\s\S]|[^"\\])*"|\/\/[^\r\n]*|\/\*[\s\S]*?\*\//g, m => !m.startsWith('/**') ? m : m
    .replace(/\*\*\/$/, '*/')
    .replace(/^(\s*\*\s*)@returns\b/gm, '$1@return')
    .replace(/^(\s*\*) +(@(?:param|return|value)\b)/gm, '$1 $2')
    .replace(/^(\s*\*)\s+@field\b/gm, '$1' + ' '.repeat(14) + '@field')
    .replace(/^(\s*\*)\s*\}\}\s*$/gm, '$1 }}')
    .replace(/(@(?:param|field)\s+\w+|@return)\s*\{\s*(\w+)\s*\}\s*:?\s*(?=\S)/g, (_, tag, type) => `${tag} {${LOWER[type] ?? type}} : `));
}

function docProblems(d) {
  const out = [];
  const lines = dedent(d.doc);
  if (lines[0] !== '/**' || lines.at(-1) !== ' */') return ['"/**" and " */" must stand on their own lines'];
  const body = lines.slice(1, -1);
  let i = 0;
  if (body[0] === ` * ${INTERNAL}`) { if (body[1] !== ' *') out.push(`blank " *" line needed after ${INTERNAL}`); i = body[1] === ' *' ? 2 : 1; }
  const first = i;
  while (i < body.length && !/^ \*\s*@/.test(body[i])) i++;
  const summary = body.slice(first, i);
  const tagged = i < body.length;
  if (tagged) { if (summary.at(-1) !== ' *') out.push('blank " *" line needed before the first tag'); else summary.pop(); }
  const text = summary.map(l => l.slice(3)).join('\n').trim();
  if (!/^[^a-z\s]/.test(text) || !/[.:!?)]$/.test(text)) out.push('summary must be a sentence: capital first, full stop last');
  if (/[{}@]/.test(text)) out.push('no braces or @ in the summary');
  if (summary.some(l => !/^ \*( \S.*)?$/.test(l)) || summary.at(-1) === ' *') out.push('summary lines must be " * Text", with no extra blank line at the end');

  const names = [];
  const tag = d.kind === 'enum' ? VALUE : PARAM;
  for (let m; i < body.length && (m = tag.exec(body[i])); i++) names.push(m[1]);
  const expected = d.kind === 'enum' ? d.values : d.params.filter(isListed).map(p => p.name);
  if (i < body.length && names.length) { if (body[i] === ' *') i++; else if (/@return/.test(body[i])) out.push('blank " *" line needed before @return'); }
  let returned = false;
  if (i < body.length) {
    if (RETURN.test(body[i])) { returned = true; i++; }
    else if (body[i] === ' * @return {{') {
      const start = ++i;
      while (i < body.length && FIELD.test(body[i])) i++;
      if (i === start || body[i] !== ' * }}') { out.push(`not the @return map shape of intersect-views: "${body[i] ?? ''}"`); i = body.length; } else i++;
      returned = true;
    }
  }
  if (i < body.length) out.push(`not in the exact format: "${body[i].trim()}"`);
  else {
    for (const n of expected) if (!names.includes(n)) out.push(d.kind === 'enum' ? `missing @value ${n}` : `missing @param ${n}`);
    if (d.kind !== 'enum') for (const n of names) if (!expected.includes(n)) out.push(`@param ${n} is not a parameter to list`);
    if (d.returnsValue && !returned) out.push('missing @return');
  }
  return out;
}

/** Returns the style problems of one file as "line: problem" strings. */
export function styleProblems(source) {
  const problems = [];
  const docs = new Set();
  for (const d of declarations(source)) {
    if (!DOCUMENTED.has(d.kind)) continue;
    if (d.doc) docs.add(source.lastIndexOf('/**', source.slice(0, d.start).trimEnd().length - 1));
    for (const text of d.doc ? docProblems(d) : ['no doc header']) problems.push(`${d.line}: ${d.kind} ${d.name}: ${text}`);
  }
  for (const m of source.matchAll(/"(?:\\[\s\S]|[^"\\])*"|\/\/[^\r\n]*|\/\*[\s\S]*?\*\//g)) {
    if (/^\/\*\*(?!\/)/.test(m[0]) && !docs.has(m.index)) problems.push(`${source.slice(0, m.index).split('\n').length}: "/**" is only for doc headers of functions, predicates, enums and types; use // here`);
  }
  const code = stripComments(source).split('\n');
  let started = false;
  source.split('\n').forEach((line, i) => {
    started ||= !!code[i].trim();
    if (started && /^\s*\/\/\s*[-=*#~_─═]{4,}/.test(line)) problems.push(`${i + 1}: no ruled banners; mark a section with "// Name {" and "// Name }"`);
    const at = line.indexOf('//', code[i].trimEnd().length);
    if (at >= 0 && !code[i].slice(at).trim() && /^\/\/[^\s/_*-]/.test(line.slice(at))) problems.push(`${i + 1}: put a space after //`);
  });
  return problems;
}
