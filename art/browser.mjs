import { existsSync } from 'node:fs';

/** An installed Edge or Chrome, used to draw pictures, so there is nothing to `npm install`. */
export function findBrowser() {
  const browser = [process.env.BROWSER_PATH, 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', 'C:/Program Files/Google/Chrome/Application/chrome.exe', '/usr/bin/google-chrome', '/usr/bin/chromium']
    .find((p) => p && existsSync(p));
  if (!browser) throw new Error('No Edge or Chrome found. Set BROWSER_PATH to the browser program.');
  return browser;
}
