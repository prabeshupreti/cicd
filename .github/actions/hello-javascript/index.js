const fs = require('node:fs');

const rawName = process.env.INPUT_WHO_TO_GREET || 'World';
const name = rawName.replace(/[\r\n]/g, ' ').trim() || 'World';
const greeting = `Hello ${name} from a JavaScript Action!`;

console.log(greeting);

if (process.env.GITHUB_OUTPUT) {
  fs.appendFileSync(process.env.GITHUB_OUTPUT, `greeting=${greeting}\n`);
}
