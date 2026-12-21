import { spawn } from 'node:child_process';

const args = process.argv.slice(2);
const env = {
  ...process.env,
  NG_BUILD_MAX_WORKERS: process.env.NG_BUILD_MAX_WORKERS || '1',
  UV_THREADPOOL_SIZE: process.env.UV_THREADPOOL_SIZE || '2',
};

const child = spawn(process.platform === 'win32' ? 'npx.cmd' : 'npx', ['ng', ...args], {
  stdio: 'inherit',
  env,
  shell: process.platform === 'win32',
});

child.on('exit', (code) => process.exit(code ?? 0));
