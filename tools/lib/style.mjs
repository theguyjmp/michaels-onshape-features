// The comment conventions of features/intersect-views, as checks. The written version is CONVENTIONS.md.
import { declarations, stripComments } from './featurescript.mjs';

const DOCUMENTED = new Set(['function', 'predicate', 'operator', 'type', 'enum']);
const UNLISTED_TYPES = new Set(['Context', 'Id']);

/** Returns the style problems of one file as "line: problem" strings. */
export function styleProblems(source) {
  const problems = [];
  for (const d of declarations(source)) {
    if (!DOCUMENTED.has(d.kind)) continue;
    const say = text => problems.push(`${d.line}: ${d.kind} ${d.name}: ${text}`);
    if (!d.doc) { say('no doc header'); continue; }
    const text = d.doc.replace(/^\/\*\*|\*\/$/g, '').split('\n').map(l => l.trim().replace(/^\* ?/, '')).join('\n').trim();
    const summary = text.split(/^\s*@/m)[0].replace('INTENDED FOR INTERNAL USE ONLY', '').trim();
    if (!/^[^a-z]/.test(summary) || !/[.:!?)`>}]$/.test(summary)) say('summary must be a sentence: capital first, full stop last');
    for (const p of d.params) if (!UNLISTED_TYPES.has(p.type) && !['context', 'id'].includes(p.name) && !new RegExp(`@param\\s+${p.name}\\b`).test(text)) say(`missing @param ${p.name}`);
    for (const m of text.matchAll(/^@param\s+(\w+)(.*)$/gm)) {
      if (!d.params.some(p => p.name === m[1])) say(`@param ${m[1]} is not a parameter`);
      else if (!/^ (\{\{?.*|: \S.*)$/.test(m[2]) || /^ \{[^{][^}]*\}(?! : \S)/.test(m[2])) say(`write "@param ${m[1]} {type} : Text."`);
    }
    if (d.returnsValue && !/^@return\b/m.test(text)) say('missing @return');
    if (/^@returns\b/m.test(text)) say('use @return, not @returns');
    for (const m of text.matchAll(/^@return\b(.*)$/gm)) if (!/^ (\{\{.*|\{[^}]+\} : \S.*)$/.test(m[1])) say('write "@return {type} : Text."');
    for (const v of d.values) if (!new RegExp(`@value\\s+${v} : \\S`).test(text)) say(`missing "@value ${v} : Text."`);
    if (!/\n\s*\*\/$/.test(d.doc)) say('doc header must end on its own line');
  }
  const code = stripComments(source).split('\n');
  source.split('\n').forEach((line, i) => {
    const at = line.indexOf('//', code[i].trimEnd().length);
    if (at >= 0 && !code[i].slice(at).trim() && /^\/\/[^\s/_*-]/.test(line.slice(at))) problems.push(`${i + 1}: put a space after //`);
  });
  return problems;
}
