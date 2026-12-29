// Applies comment edits to .fs files and refuses anything that touches code.
// Usage: node tools/comment.mjs [--dry] [--lines A-B] <edits file>...   (format: tools/README.md)
import fs from 'node:fs';
import path from 'node:path';
import { stripComments } from './lib/featurescript.mjs';
import { normalizeDocs, styleProblems } from './lib/style.mjs';

const root = path.resolve(import.meta.dirname, '..');
const args = process.argv.slice(2);
const dry = args.includes('--dry');
const range = args.includes('--lines') ? args[args.indexOf('--lines') + 1].split('-').map(Number) : [1, Infinity];
const inputs = args.filter((a, i) => !a.startsWith('--') && args[i - 1] !== '--lines');
const errors = [];
const CREDIT = /copyright|licen[cs]e|https?:\/\/|thank|reference:|written by|derivation of|credit/i;

const edits = new Map(); // file -> [{ op, from, to, text, at }]
for (const input of inputs) {
  let file, edit;
  fs.readFileSync(input, 'utf8').split(/\r?\n/).forEach((line, i) => {
    let m;
    if ((m = /^## (features\/\S+\.fs)\s*$/.exec(line))) { file = m[1]; edit = null; if (!edits.has(file)) edits.set(file, []); }
    else if ((m = /^@@ (\d+)(?:-(\d+))? (above|replace|trailing|delete)\s*$/.exec(line))) {
      if (!file) throw new Error(`${input}:${i + 1}: edit before any "## file" line`);
      edits.get(file).push(edit = { op: m[3], from: +m[1], to: +(m[2] ?? m[1]), text: [], at: `${path.basename(input)}:${i + 1}` });
    } else if (edit) edit.text.push(line);
    else if (line.trim()) errors.push(`${path.basename(input)}:${i + 1}: text outside an edit`);
  });
}

const codeLines = s => stripComments(s).split('\n').map(l => l.trimEnd()).filter(Boolean);

for (const [file, list] of edits) {
  const source = fs.readFileSync(path.join(root, file), 'utf8');
  const lines = source.split('\n');
  const code = stripComments(source).split('\n');
  const above = new Map(), removed = new Set(), trailing = new Map();
  for (const e of list) {
    const bad = why => errors.push(`${e.at}: ${file}:${e.from} ${why}`);
    while (e.text.length && !e.text.at(-1).trim()) e.text.pop();
    while (e.text.length && !e.text[0].trim()) e.text.shift();
    if (e.from < 1 || e.to > lines.length || e.to < e.from) { bad('line out of range'); continue; }
    if (e.op !== 'delete' && stripComments(e.text.join('\n')).trim()) { bad('text is not only comments'); continue; }
    if (e.op !== 'delete' && !e.text.length) { bad('no text'); continue; }
    if (e.op === 'replace' || e.op === 'delete') {
      const span = Array.from({ length: e.to - e.from + 1 }, (_, i) => e.from + i);
      if (span.some(n => code[n - 1].trim())) { bad('has code on it; only whole comment lines can be replaced'); continue; }
      if (span.some(n => removed.has(n))) { bad('edited twice'); continue; }
      for (const n of span) if (CREDIT.test(lines[n - 1]) && !e.text.join('\n').includes(/https?:\/\/\S+/.exec(lines[n - 1])?.[0] ?? lines[n - 1].replace(/^[\s/*]+/, '').trim())) bad(`drops a credit: ${lines[n - 1].trim()}`);
      span.forEach(n => removed.add(n));
    }
    if (e.op === 'trailing') {
      if (!code[e.from - 1].trim() || e.text.length !== 1 || !e.text[0].trim().startsWith('//')) { bad('trailing needs a code line and one // line'); continue; }
      trailing.set(e.from, e.text[0].trim());
    } else if (e.op !== 'delete') {
      if (above.has(e.from)) above.get(e.from).push(...e.text); else above.set(e.from, [...e.text]);
    }
  }
  const out = [], origin = [];
  const push = (text, n) => { out.push(text); origin.push(n); };
  lines.forEach((line, i) => {
    const n = i + 1;
    if (above.has(n)) {
      let next = i;
      while (next < lines.length - 1 && !code[next].trim()) next++;
      const indent = /^\s*/.exec(lines[removed.has(n) ? next : i].trim() ? lines[removed.has(n) ? next : i] : lines[next])[0];
      const text = above.get(n);
      const base = Math.min(...text.filter(t => t.trim() && !/^\s*\*/.test(t)).map(t => /^\s*/.exec(t)[0].length));
      if (text[0].trim().startsWith('/**') && out.length && out.at(-1).trim()) push('', n);
      for (const t of text) push(t.trim() ? indent + (/^\s*\*/.test(t) ? ' ' + t.trim() : t.slice(base).trimEnd()) : '', n);
    }
    if (removed.has(n)) return;
    push(trailing.has(n) ? stripComments(source).split('\n')[i].trimEnd() + ' ' + trailing.get(n) : line, n);
  });
  const result = normalizeDocs(out.join('\n'));
  if (codeLines(result).join('\n') !== codeLines(source).join('\n')) { errors.push(`${file}: code would change`); continue; }
  const problems = styleProblems(result).map(p => { const [n, ...rest] = p.split(':'); return { n: origin[n - 1], text: rest.join(':') }; }).filter(p => p.n >= range[0] && p.n <= range[1]);
  console.log(`${file}: ${list.length} edits, ${problems.length} style problems left`);
  for (const p of problems) console.log(`  ${p.n}:${p.text}`);
  if (!dry && !errors.length) fs.writeFileSync(path.join(root, file), result);
}
if (errors.length) { console.error('ERRORS (nothing after the first one is written)\n' + errors.join('\n')); process.exit(1); }
