// Writes features/<slug>/*.fs and features.json from a raw Onshape export.
// A file whose code did not change keeps its comments; the others are listed, since their comments need redoing.
// Usage: node tools/ingest.mjs <elems.json> <raw dir>   (formats: see tools/README.md)
import fs from 'node:fs';
import path from 'node:path';
import { codeHash } from './lib/featurescript.mjs';

const root = path.resolve(import.meta.dirname, '..');
const [listFile, rawDir] = process.argv.slice(2);
if (!listFile || !rawDir) throw new Error('usage: ingest.mjs <elems.json> <raw dir>');

const slugify = s => s.replace(/\((pascoe|depricated)\)?|\(pa$/gi, '').replace(/\+/g, ' plus ').replace(/&/g, ' and ')
  .replace(/([a-z])([A-Z])/g, '$1-$2').toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
const link = (d, w, e) => `https://cad.onshape.com/documents/${d}/w/${w}/e/${e}`;

const used = new Set();
const replaced = [];
const features = JSON.parse(fs.readFileSync(listFile, 'utf8')).map(f => {
  const balanced = f.name.split('(').length === f.name.split(')').length;
  const name = balanced ? f.name : f.name.replace(/\s*\([^)]*$/, '');
  const slug = slugify(name);
  if (used.has(slug)) throw new Error('duplicate slug ' + slug);
  used.add(slug);
  const names = new Set();
  const studios = f.elements.filter(e => e.type === 'FEATURESTUDIO').map(e => {
    const code = JSON.parse(fs.readFileSync(path.join(rawDir, e.id + '.json'), 'utf8')).contents;
    if (typeof code !== 'string') throw new Error('no contents for ' + e.id);
    const out = { name: e.name, elementId: e.id, microversion: e.mv, url: link(f.d, f.w, e.id) };
    const body = code.replace(/^\s*(FeatureScript \d+;|import\(.*\);|\/\/.*)?\s*$/gm, '').trim();
    if (!body) return { ...out, file: null };
    const file = `features/${slug}/${slugify(e.name.replace(/\.fs$/, ''))}.fs`;
    if (names.has(file)) throw new Error('duplicate file ' + file);
    names.add(file);
    fs.mkdirSync(path.join(root, 'features', slug), { recursive: true });
    const target = path.join(root, file), hash = codeHash(code);
    if (!fs.existsSync(target) || codeHash(fs.readFileSync(target, 'utf8')) !== hash) {
      fs.writeFileSync(target, code);
      replaced.push(file);
    }
    return { ...out, file, codeHash: hash };
  });
  return { slug, name, description: f.description, developer: f.developer, starred: f.star,
    deprecated: /DEPRICATED/i.test(f.name + f.description), documentId: f.d, url: link(f.d, f.w, f.e), studios,
    otherTabs: f.elements.filter(e => e.type !== 'FEATURESTUDIO').map(e => ({ name: e.name, elementId: e.id, type: e.data })) };
});
fs.writeFileSync(path.join(root, 'features.json'), JSON.stringify(features, null, 2) + '\n');
console.log(`${features.length} features, ${features.flatMap(f => f.studios).filter(s => s.file).length} files, ${replaced.length} new or changed`);
if (replaced.length) console.log(replaced.join('\n'));
