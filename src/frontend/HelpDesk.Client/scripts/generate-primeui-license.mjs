import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { parseEnv } from 'node:util';
import { fileURLToPath } from 'node:url';

const projectRoot = path.resolve(
  path.dirname(fileURLToPath(import.meta.url)),
  '..',
);

const localConfigPath = path.resolve(projectRoot, '../../../.env');
const generatedConfigPath = path.join(
  projectRoot,
  'public',
  'primeui-license.generated.js',
);

const generatedMarker = '// Generated locally by scripts/generate-primeui-license.mjs.\n';

if (!existsSync(localConfigPath)) {
  throw new Error(`Environment file not found: ${localConfigPath}`);
}

const localConfig = parseEnv(readFileSync(localConfigPath, 'utf8'));
const licenseKey = localConfig.PRIMEUI_LICENSE_KEY?.trim() ?? '';

if (!licenseKey) {
  throw new Error('PRIMEUI_LICENSE_KEY is missing from the repository .env file.');
}

if (
  existsSync(generatedConfigPath) &&
  !readFileSync(generatedConfigPath, 'utf8').startsWith(generatedMarker)
) {
  throw new Error('Refusing to overwrite an existing non-generated file.');
}

writeFileSync(
  generatedConfigPath,
  `${generatedMarker}globalThis.__PRIMEUI_LICENSE__ = ${JSON.stringify(licenseKey)};\n`,
  'utf8',
);

console.log('PrimeUI license configuration generated successfully.');
