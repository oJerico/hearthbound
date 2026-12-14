const status = document.querySelector('#status');
const answer = document.querySelector('#answer');
const button = document.querySelector('button');
const revision = new URL(import.meta.url).searchParams.get('v');
let checks = 0;

function failed(error) {
    status.textContent = 'Check failed. Reload to retry.';
    status.dataset.state = 'failed';
    button.querySelector('span').textContent = 'Reload';
    button.onclick = () => location.reload();
    button.disabled = false;
    console.error(error);
}

try {
    const { dotnet } = await import('./_framework/dotnet.js?v=' + revision);
    // A missing assembly can leave the runtime waiting indefinitely.
    let timer;
    const timeout = new Promise((_, reject) => {
        timer = setTimeout(() => reject(new Error('Runtime load timed out')), 30000);
    });
    const runtime = await Promise.race([dotnet.create(), timeout])
        .finally(() => clearTimeout(timer));
    const { Program } = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
    function check() {
        try {
            const total = Program.SumTo(100);
            answer.textContent = total.toString();
            if (total !== 5050n) throw new Error('Unexpected sum');
            checks++;
            status.textContent = checks === 1 ? 'Check passed' : checks + ' checks passed';
            status.dataset.state = 'passed';
        } catch (error) {
            failed(error);
        }
    }
    button.disabled = false;
    button.onclick = check;
    check();
} catch (error) {
    failed(error);
}
