// Generates README.md, catalog.json, tags/*.md and features/*/README.md from features.json, tools/tags.json and the code.
// Usage: node tools/build.mjs [--check]   (--check writes nothing and fails if anything is stale, untagged, undocumented or if code changed)
import fs from 'node:fs';
import path from 'node:path';
import { codeHash, stripComments } from './lib/featurescript.mjs';
import { styleProblems } from './lib/style.mjs';

const root = path.resolve(import.meta.dirname, '..');
const check = process.argv.includes('--check');
const read = p => fs.readFileSync(path.join(root, p), 'utf8');
const features = JSON.parse(read('features.json'));
const rules = Object.entries(JSON.parse(read('tools/tags.json'))).map(([tag, [about, re]]) => ({ tag, about, re: new RegExp(re) }));
const externals = JSON.parse(read('tools/external-documents.json'));
const errors = [];
const LIBRARY = { tag: 'function_library', about: 'Reusable functions with no feature or table of their own' };

const fileByElement = new Map(features.flatMap(f => f.studios.filter(s => s.file).map(s => [s.elementId, s.file])));
const tabByElement = new Map(features.flatMap(f => [...f.studios, ...f.otherTabs].map(t => [t.elementId, { ...t, feature: f }])));

function resolveImport(target, feature) {
  const parts = target.split('/');
  const element = parts.at(-1);
  if (fileByElement.has(element)) return { path: target, file: fileByElement.get(element) };
  const tab = tabByElement.get(element);
  if (tab) return { path: target, tab: tab.name, feature: tab.feature.slug };
  const docId = parts.length === 3 ? parts[0] : feature.documentId;
  const document = externals[docId] ?? features.find(f => f.documentId === docId)?.name;
  if (!document) errors.push(`unknown import ${target} in ${feature.slug}`);
  return { path: target, external: document + (parts.length === 3 ? '' : ' (deleted tab)') };
}

const catalog = features.map(f => {
  const files = f.studios.filter(s => s.file).map(s => {
    const source = read(s.file);
    if (codeHash(source) !== s.codeHash) errors.push(`${s.file}: code differs from Onshape`);
    errors.push(...styleProblems(source).map(p => `${s.file}:${p}`));
    const code = stripComments(source);
    const lines = code.split('\n');
    const tags = {};
    for (const r of rules) {
      // import lines only name a module, they do not show how to use it
      const hits = lines.flatMap((l, i) => r.re.test(l) && !/^\s*(export\s+)?(\w+::)?import\(/.test(l) ? [i + 1] : []);
      if (hits.length) tags[r.tag] = hits;
    }
    if (!/\bdefine(Feature|Table|SheetMetalFeature)\s*\(/.test(code)) tags[LIBRARY.tag] = [1];
    const imports = [...new Set([...code.matchAll(/import\(\s*path\s*:\s*"([^"]+)"/g)].map(m => m[1]))];
    return { file: s.file, studio: s.name, url: s.url, lines: lines.length, tags,
      std: imports.filter(p => p.startsWith('onshape/')), imports: imports.filter(p => !p.startsWith('onshape/')).map(p => resolveImport(p, f)) };
  });
  const tags = [...new Set(files.flatMap(x => Object.keys(x.tags)))].sort();
  if (!files.length) errors.push('no code: ' + f.slug);
  if (!tags.length) errors.push('no tags: ' + f.slug);
  const { slug, name, description, developer, starred, deprecated, url } = f;
  return { slug, name, description, developer, starred, deprecated, url, tags, files };
});

const allFiles = catalog.flatMap(f => f.files.map(x => ({ ...x, feature: f })));
const out = new Map();
const cell = s => s.replace(/\|/g, '\\|');
out.set('catalog.json', JSON.stringify(catalog, null, 1).replace(/\[\s+([\d,\s]+?)\s+\]/g, (_, n) => `[${n.replace(/\s+/g, '')}]`) + '\n');

for (const f of catalog) {
  const importRows = f.files.flatMap(x => x.imports.map(i => `- \`${path.posix.basename(x.file)}\` → ` +
    (i.file ? `[${i.file}](../../${i.file})` : i.tab ? `tab "${i.tab}" in ${i.feature}` : i.external)));
  out.set(`features/${f.slug}/README.md`, `---
name: ${JSON.stringify(f.name)}
tags: [${f.tags.join(', ')}]
source: ${f.url}
---

# ${f.name}

${f.description}

${f.deprecated ? 'Deprecated by the author.\n\n' : ''}Developer: ${f.developer} · [Open in Onshape](${f.url})

| File | Lines | Tab |
|---|---|---|
${f.files.map(x => `| [${path.posix.basename(x.file)}](${path.posix.basename(x.file)}) | ${x.lines} | [${cell(x.studio)}](${x.url}) |`).join('\n')}

Tags: ${f.tags.map(t => `[${t}](../../tags/${t}.md)`).join(' · ')}
${importRows.length ? `\n## Imports\n\n${[...new Set(importRows)].join('\n')}\n` : ''}`);
}

const tagRows = [];
for (const { tag, about } of [...rules, LIBRARY]) {
  const files = allFiles.filter(x => x.tags[tag]).sort((a, b) => a.lines - b.lines);
  if (!files.length) { errors.push('tag matches nothing: ' + tag); continue; }
  tagRows.push(`| [${tag}](tags/${tag}.md) | ${files.length} | ${about} |`);
  out.set(`tags/${tag}.md`, `# ${tag}

${about}. Shortest file first.

| File | Lines | Where |
|---|---|---|
${files.map(x => `| [${x.file.replace('features/', '')}](../${x.file}) | ${x.lines} | ${x.tags[tag].slice(0, 5).map(n => `[L${n}](../${x.file}#L${n})`).join(' ')}${x.tags[tag].length > 5 ? ` +${x.tags[tag].length - 5}` : ''} |`).join('\n')}
`);
}

out.set('README.md', read('tools/readme-header.md').replace('{{features}}', catalog.length).replace('{{files}}', allFiles.length) + `
## Tags

| Tag | Files | What it shows |
|---|---|---|
${tagRows.join('\n')}

## Features

⭐ = the author's favourites.

| Feature | What it does | Tags |
|---|---|---|
${catalog.map(f => `| ${f.starred ? '⭐ ' : ''}[${cell(f.name)}](features/${f.slug}/) | ${cell(f.description)} | ${f.tags.join(', ')} |`).join('\n')}
`);

const walk = d => fs.existsSync(path.join(root, d)) ? fs.readdirSync(path.join(root, d), { withFileTypes: true })
  .flatMap(e => e.isDirectory() ? walk(`${d}/${e.name}`) : [`${d}/${e.name}`]) : [];
const expected = new Set([...out.keys(), ...fileByElement.values()]);
for (const p of [...walk('features'), ...walk('tags')]) if (!expected.has(p)) errors.push('unlisted file: ' + p);
for (const [p, text] of out) {
  if (check) { if (!fs.existsSync(path.join(root, p)) || read(p) !== text) errors.push('stale: ' + p); continue; }
  fs.mkdirSync(path.dirname(path.join(root, p)), { recursive: true });
  fs.writeFileSync(path.join(root, p), text);
}
console.log(`${catalog.length} features, ${allFiles.length} files, ${tagRows.length} tags, ${errors.length} errors`);
if (errors.length) { console.error(errors.join('\n')); process.exit(1); }
