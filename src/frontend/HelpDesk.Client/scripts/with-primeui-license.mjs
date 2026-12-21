import { spawn } from 'node:child_process';
import { existsSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { parseEnv } from 'node:util';
import { fileURLToPath } from 'node:url';

const projectRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const localConfigPath = path.join(projectRoot, './../../../../.env');
const generatedConfigPath = path.join(projectRoot, 'public', 'primeui-license.generated.js');
const angularCliPath = path.join(projectRoot, 'node_modules', '@angular', 'cli', 'bin', 'ng.js');
const generatedMarker = '// Generated locally by scripts/with-primeui-license.mjs.\n';
const angularArguments = process.argv.slice(2);

if (!existsSync(angularCliPath)) {
  throw new Error('Angular CLI is unavailable. Restore the frontend dependencies before running this command.');
}

if (existsSync(generatedConfigPath) && !readFileSync(generatedConfigPath, 'utf8').startsWith(generatedMarker)) {
  throw new Error('Refusing to overwrite the existing PrimeUI license runtime configuration.');
}

const localConfig = existsSync(localConfigPath)
  ? parseEnv(readFileSync(localConfigPath, 'utf8'))
  : {};
const licenseKey = localConfig.PRIMEUI_LICENSE_KEY?.trim() ?? '';

if (existsSync(localConfigPath) && !licenseKey) {
  throw new Error('PRIMEUI_LICENSE_KEY is missing from the local ./../../../../.env file.');
}

writeFileSync(
  generatedConfigPath,
  `${generatedMarker}globalThis.__PRIMEUI_LICENSE__ = ${JSON.stringify(licenseKey)};\n`,
  'utf8',
);

try {
  const angularProcess = spawn(process.execPath, [angularCliPath, ...angularArguments], {
    cwd: projectRoot,
    stdio: 'inherit',
  });

  for (const signal of ['SIGINT', 'SIGTERM']) {
    process.once(signal, () => angularProcess.kill(signal));
  }

  const exitCode = await new Promise((resolve, reject) => {
    angularProcess.once('error', reject);
    angularProcess.once('exit', (code, signal) => resolve(code ?? (signal === 'SIGINT' ? 130 : 1)));
  });

  process.exitCode = exitCode;
} finally {
  rmSync(generatedConfigPath, { force: true });
}
